import React, { useEffect, useState } from 'react';
import { 
  fetchCustomers, 
  createCustomer, 
  updateCustomer, 
  deleteCustomer,
  blockCustomerRenewal 
} from '../services/api';
import { 
  Modal, 
  FormGroup, 
  Alert, 
  DeleteConfirmModal, 
  useForm 
} from '../components/FormComponents';

export default function Customers() {
  const [customers, setCustomers] = useState([]);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isDeleteModalOpen, setIsDeleteModalOpen] = useState(false);
  const [editingCustomer, setEditingCustomer] = useState(null);
  const [alertMessage, setAlertMessage] = useState('');
  const [alertType, setAlertType] = useState('info');
  const [isLoading, setIsLoading] = useState(true);

  const token = localStorage.getItem('fc_token');

  // Load customers
  const loadCustomers = async () => {
    try {
      setIsLoading(true);
      const res = await fetchCustomers(token);
      setCustomers(res.data);
    } catch (error) {
      setAlertMessage('Failed to load customers');
      setAlertType('danger');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    if (!token) return;
    loadCustomers();
  }, [token]);

  // Form management
  const form = useForm(
    { name: '', email: '', phone: '', membershipStatus: 'Active' },
    async (values) => {
      try {
        if (editingCustomer) {
          await updateCustomer(editingCustomer.id, values, token);
          setAlertMessage('Customer updated successfully');
        } else {
          await createCustomer(values, token);
          setAlertMessage('Customer created successfully');
        }
        setAlertType('success');
        setIsModalOpen(false);
        form.reset();
        await loadCustomers();
      } catch (error) {
        setAlertMessage(error.response?.data?.message || 'Operation failed');
        setAlertType('danger');
      }
    }
  );

  const handleEdit = (customer) => {
    setEditingCustomer(customer);
    form.setValues({
      name: customer.name || '',
      email: customer.email || '',
      phone: customer.phone || '',
      membershipStatus: customer.membershipStatus || 'Active'
    });
    setIsModalOpen(true);
  };

  const handleCreate = () => {
    setEditingCustomer(null);
    form.reset();
    setIsModalOpen(true);
  };

  const handleDelete = async (customer) => {
    setEditingCustomer(customer);
    setIsDeleteModalOpen(true);
  };

  const confirmDelete = async () => {
    try {
      await deleteCustomer(editingCustomer.id, token);
      setAlertMessage('Customer deleted successfully');
      setAlertType('success');
      setIsDeleteModalOpen(false);
      await loadCustomers();
    } catch (error) {
      setAlertMessage('Failed to delete customer');
      setAlertType('danger');
    }
  };

  const handleBlockRenewal = async (customer) => {
    try {
      const shouldBlock = !customer.renewalBlocked;
      await blockCustomerRenewal(customer.id, shouldBlock, token);
      setAlertMessage(`Renewal ${shouldBlock ? 'blocked' : 'unblocked'}`);
      setAlertType('success');
      await loadCustomers();
    } catch (error) {
      setAlertMessage('Failed to update renewal status');
      setAlertType('danger');
    }
  };

  if (isLoading) return <div className="spinner-border">Loading...</div>;

  return (
    <div>
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h2>Customers</h2>
        <button className="btn btn-primary" onClick={handleCreate}>
          + Add Customer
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
              <th>Name</th>
              <th>Email</th>
              <th>Phone</th>
              <th>Status</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {customers.map(c => (
              <tr key={c.id}>
                <td><strong>{c.name}</strong></td>
                <td>{c.email}</td>
                <td>{c.phone}</td>
                <td>
                  <span className={`badge ${c.renewalBlocked ? 'bg-warning' : 'bg-success'}`}>
                    {c.renewalBlocked ? 'Renewal Blocked' : 'Active'}
                  </span>
                </td>
                <td>
                  <button 
                    className="btn btn-sm btn-info me-2" 
                    onClick={() => handleEdit(c)}
                  >
                    Edit
                  </button>
                  <button 
                    className={`btn btn-sm me-2 ${c.renewalBlocked ? 'btn-warning' : 'btn-outline-warning'}`}
                    onClick={() => handleBlockRenewal(c)}
                  >
                    {c.renewalBlocked ? 'Unblock' : 'Block'}
                  </button>
                  <button 
                    className="btn btn-sm btn-danger" 
                    onClick={() => handleDelete(c)}
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Create/Edit Modal */}
      <Modal
        isOpen={isModalOpen}
        title={editingCustomer ? `Edit ${editingCustomer.name}` : 'Add New Customer'}
        onClose={() => {
          setIsModalOpen(false);
          form.reset();
        }}
        onSubmit={form.handleSubmit}
        isLoading={form.isLoading}
      >
        <FormGroup
          label="Name"
          name="name"
          value={form.values.name}
          onChange={form.handleChange}
          error={form.errors.name}
          required
        />
        <FormGroup
          label="Email"
          name="email"
          type="email"
          value={form.values.email}
          onChange={form.handleChange}
          error={form.errors.email}
          required
        />
        <FormGroup
          label="Phone"
          name="phone"
          value={form.values.phone}
          onChange={form.handleChange}
          error={form.errors.phone}
        />
      </Modal>

      {/* Delete Confirmation Modal */}
      <DeleteConfirmModal
        isOpen={isDeleteModalOpen}
        itemName={editingCustomer?.name}
        onClose={() => setIsDeleteModalOpen(false)}
        onConfirm={confirmDelete}
        isLoading={form.isLoading}
      />
    </div>
  );
}
