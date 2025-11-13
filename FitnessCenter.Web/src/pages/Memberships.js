import React, { useEffect, useState } from 'react';
import { 
  fetchMemberships, 
  fetchCustomers,
  fetchPlans,
  startMembership, 
  freezeMembership, 
  extendMembership 
} from '../services/api';
import { 
  Modal, 
  FormSelect,
  FormGroup,
  Alert, 
  useForm 
} from '../components/FormComponents';

export default function Memberships() {
  const [memberships, setMemberships] = useState([]);
  const [customers, setCustomers] = useState([]);
  const [plans, setPlans] = useState([]);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [alertMessage, setAlertMessage] = useState('');
  const [alertType, setAlertType] = useState('info');
  const [isLoading, setIsLoading] = useState(true);

  const token = localStorage.getItem('fc_token');

  const loadData = async () => {
    try {
      setIsLoading(true);
      const [memRes, custRes, planRes] = await Promise.all([
        fetchMemberships(token),
        fetchCustomers(token),
        fetchPlans(token)
      ]);
      setMemberships(memRes.data);
      setCustomers(custRes.data);
      setPlans(planRes.data);
    } catch (error) {
      setAlertMessage('Failed to load data');
      setAlertType('danger');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    if (!token) return;
    loadData();
  }, [token]);

  const form = useForm(
    { customerId: '', planId: '', extendMonths: '' },
    async (values) => {
      try {
        if (values.extendMonths) {
          // Extend mode
          const membershipId = values.customerId; // Reusing customerId for membership ID in extend case
          await extendMembership(membershipId, parseInt(values.extendMonths), token);
          setAlertMessage('Membership extended successfully');
        } else {
          // Start new membership
          await startMembership(values.customerId, values.planId, token);
          setAlertMessage('Membership started successfully');
        }
        setAlertType('success');
        setIsModalOpen(false);
        form.reset();
        await loadData();
      } catch (error) {
        setAlertMessage(error.response?.data?.message || 'Operation failed');
        setAlertType('danger');
      }
    }
  );

  const handleFreeze = async (membership) => {
    try {
      await freezeMembership(membership.id, token);
      setAlertMessage('Membership frozen successfully');
      setAlertType('success');
      await loadData();
    } catch (error) {
      setAlertMessage('Failed to freeze membership');
      setAlertType('danger');
    }
  };

  const getCustomerName = (id) => customers.find(c => c.id === id)?.name || `Customer #${id}`;
  const getPlanName = (id) => plans.find(p => p.id === id)?.name || `Plan #${id}`;

  if (isLoading) return <div className="spinner-border">Loading...</div>;

  return (
    <div>
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h2>Memberships</h2>
        <button className="btn btn-primary" onClick={() => {
          form.setValues({ customerId: '', planId: '', extendMonths: '' });
          setIsModalOpen(true);
        }}>
          + Start Membership
        </button>
      </div>

      <Alert 
        type={alertType} 
        message={alertMessage} 
        onClose={() => setAlertMessage('')} 
      />

      <div className="table-responsive">
        <table className="table table-hover">
          <thead className="table-light">
            <tr>
              <th>Customer</th>
              <th>Plan</th>
              <th>Start Date</th>
              <th>End Date</th>
              <th>Status</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {memberships.map(m => (
              <tr key={m.id}>
                <td><strong>{getCustomerName(m.customerId)}</strong></td>
                <td>{getPlanName(m.planId)}</td>
                <td>{new Date(m.startDate).toLocaleDateString()}</td>
                <td>{new Date(m.endDate).toLocaleDateString()}</td>
                <td>
                  <span className={`badge ${m.status === 'Active' ? 'bg-success' : m.status === 'Expired' ? 'bg-danger' : 'bg-warning'}`}>
                    {m.status}
                  </span>
                </td>
                <td>
                  {m.status === 'Active' && (
                    <>
                      <button 
                        className="btn btn-sm btn-warning me-2" 
                        onClick={() => {
                          form.setValues({ customerId: m.id.toString(), planId: '', extendMonths: '1' });
                          setIsModalOpen(true);
                        }}
                      >
                        Extend
                      </button>
                      <button 
                        className="btn btn-sm btn-secondary" 
                        onClick={() => handleFreeze(m)}
                      >
                        Freeze
                      </button>
                    </>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Modal */}
      <Modal
        isOpen={isModalOpen}
        title={form.values.extendMonths ? 'Extend Membership' : 'Start New Membership'}
        onClose={() => {
          setIsModalOpen(false);
          form.reset();
        }}
        onSubmit={form.handleSubmit}
        isLoading={form.isLoading}
      >
        {!form.values.extendMonths ? (
          <>
            <FormSelect
              label="Customer"
              name="customerId"
              value={form.values.customerId}
              onChange={form.handleChange}
              options={customers}
              error={form.errors.customerId}
              required
            />
            <FormSelect
              label="Plan"
              name="planId"
              value={form.values.planId}
              onChange={form.handleChange}
              options={plans}
              error={form.errors.planId}
              required
            />
          </>
        ) : (
          <FormGroup
            label="Extend by (months)"
            name="extendMonths"
            type="number"
            value={form.values.extendMonths}
            onChange={form.handleChange}
            error={form.errors.extendMonths}
            required
            placeholder="1"
          />
        )}
      </Modal>
    </div>
  );
}
