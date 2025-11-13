import React, { useEffect, useState } from 'react';
import { 
  fetchPlans, 
  createPlan, 
  updatePlan, 
  deletePlan 
} from '../services/api';
import { 
  Modal, 
  FormGroup, 
  FormTextarea,
  Alert, 
  DeleteConfirmModal, 
  useForm 
} from '../components/FormComponents';

export default function Plans() {
  const [plans, setPlans] = useState([]);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isDeleteModalOpen, setIsDeleteModalOpen] = useState(false);
  const [editingPlan, setEditingPlan] = useState(null);
  const [alertMessage, setAlertMessage] = useState('');
  const [alertType, setAlertType] = useState('info');
  const [isLoading, setIsLoading] = useState(true);

  const token = localStorage.getItem('fc_token');

  const loadPlans = async () => {
    try {
      setIsLoading(true);
      const res = await fetchPlans(token);
      setPlans(res.data);
    } catch (error) {
      setAlertMessage('Failed to load plans');
      setAlertType('danger');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    if (!token) return;
    loadPlans();
  }, [token]);

  const form = useForm(
    { name: '', durationMonths: '', price: '', description: '' },
    async (values) => {
      try {
        const payload = {
          name: values.name,
          durationMonths: parseInt(values.durationMonths),
          price: parseFloat(values.price),
          description: values.description
        };

        if (editingPlan) {
          await updatePlan(editingPlan.id, payload, token);
          setAlertMessage('Plan updated successfully');
        } else {
          await createPlan(payload, token);
          setAlertMessage('Plan created successfully');
        }
        setAlertType('success');
        setIsModalOpen(false);
        form.reset();
        await loadPlans();
      } catch (error) {
        setAlertMessage(error.response?.data?.message || 'Operation failed');
        setAlertType('danger');
      }
    }
  );

  const handleEdit = (plan) => {
    setEditingPlan(plan);
    form.setValues({
      name: plan.name || '',
      durationMonths: plan.durationMonths || '',
      price: plan.price || '',
      description: plan.description || ''
    });
    setIsModalOpen(true);
  };

  const handleCreate = () => {
    setEditingPlan(null);
    form.reset();
    setIsModalOpen(true);
  };

  const handleDelete = (plan) => {
    setEditingPlan(plan);
    setIsDeleteModalOpen(true);
  };

  const confirmDelete = async () => {
    try {
      await deletePlan(editingPlan.id, token);
      setAlertMessage('Plan deleted successfully');
      setAlertType('success');
      setIsDeleteModalOpen(false);
      await loadPlans();
    } catch (error) {
      setAlertMessage('Failed to delete plan');
      setAlertType('danger');
    }
  };

  if (isLoading) return <div className="spinner-border">Loading...</div>;

  return (
    <div>
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h2>Membership Plans</h2>
        <button className="btn btn-primary" onClick={handleCreate}>
          + Add Plan
        </button>
      </div>

      <Alert 
        type={alertType} 
        message={alertMessage} 
        onClose={() => setAlertMessage('')} 
      />

      <div className="row">
        {plans.map(p => (
          <div key={p.id} className="col-md-6 col-lg-4 mb-4">
            <div className="card">
              <div className="card-body">
                <h5 className="card-title">{p.name}</h5>
                <p className="card-text text-muted">{p.description}</p>
                <p className="card-text">
                  <strong>Duration:</strong> {p.durationMonths} month{p.durationMonths > 1 ? 's' : ''}<br/>
                  <strong>Price:</strong> ${p.price.toFixed(2)}
                </p>
              </div>
              <div className="card-footer bg-white">
                <button 
                  className="btn btn-sm btn-info me-2" 
                  onClick={() => handleEdit(p)}
                >
                  Edit
                </button>
                <button 
                  className="btn btn-sm btn-danger" 
                  onClick={() => handleDelete(p)}
                >
                  Delete
                </button>
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* Create/Edit Modal */}
      <Modal
        isOpen={isModalOpen}
        title={editingPlan ? `Edit ${editingPlan.name}` : 'Add New Plan'}
        onClose={() => {
          setIsModalOpen(false);
          form.reset();
        }}
        onSubmit={form.handleSubmit}
        isLoading={form.isLoading}
      >
        <FormGroup
          label="Plan Name"
          name="name"
          value={form.values.name}
          onChange={form.handleChange}
          error={form.errors.name}
          required
          placeholder="e.g., Monthly, Quarterly, Annual"
        />
        <FormGroup
          label="Duration (Months)"
          name="durationMonths"
          type="number"
          value={form.values.durationMonths}
          onChange={form.handleChange}
          error={form.errors.durationMonths}
          required
          placeholder="1"
        />
        <FormGroup
          label="Price ($)"
          name="price"
          type="number"
          step="0.01"
          value={form.values.price}
          onChange={form.handleChange}
          error={form.errors.price}
          required
          placeholder="50.00"
        />
        <FormTextarea
          label="Description"
          name="description"
          value={form.values.description}
          onChange={form.handleChange}
          error={form.errors.description}
          placeholder="Plan details and benefits..."
          rows={3}
        />
      </Modal>

      {/* Delete Confirmation Modal */}
      <DeleteConfirmModal
        isOpen={isDeleteModalOpen}
        itemName={editingPlan?.name}
        onClose={() => setIsDeleteModalOpen(false)}
        onConfirm={confirmDelete}
        isLoading={form.isLoading}
      />
    </div>
  );
}
