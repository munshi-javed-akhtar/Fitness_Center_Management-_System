import axios from 'axios';

const api = axios.create({ baseURL: process.env.REACT_APP_API_URL || 'http://localhost:5000' });

// ============ AUTH ============
export const login = (username, password) => 
  api.post('/api/token/login', { username, password });

export const refreshToken = (refreshToken) => 
  api.post('/api/token/refresh', { refreshToken });

export const logout = (refreshToken) => 
  api.post('/api/token/logout', { refreshToken });

export const forgotPassword = (email) => 
  api.post('/api/token/forgot-password', { email });

export const resetPassword = (userId, token, newPassword) => 
  api.post('/api/token/reset-password', { userId, token, newPassword });

export const changePassword = (currentPassword, newPassword) => 
  api.post('/api/token/change-password', { currentPassword, newPassword });

// ============ CUSTOMERS ============
export const fetchCustomers = (token) => 
  api.get('/api/customers', { headers: { Authorization: `Bearer ${token}` } });

export const fetchCustomer = (id, token) => 
  api.get(`/api/customers/${id}`, { headers: { Authorization: `Bearer ${token}` } });

export const createCustomer = (data, token) => 
  api.post('/api/customers', data, { headers: { Authorization: `Bearer ${token}` } });

export const updateCustomer = (id, data, token) => 
  api.put(`/api/customers/${id}`, data, { headers: { Authorization: `Bearer ${token}` } });

export const deleteCustomer = (id, token) => 
  api.delete(`/api/customers/${id}`, { headers: { Authorization: `Bearer ${token}` } });

export const blockCustomerRenewal = (id, block, token) => 
  api.post(`/api/customers/${id}/blockRenewal?block=${block}`, {}, { headers: { Authorization: `Bearer ${token}` } });

// ============ PLANS ============
export const fetchPlans = (token) => 
  api.get('/api/plans', { headers: { Authorization: `Bearer ${token}` } });

export const fetchPlan = (id, token) => 
  api.get(`/api/plans/${id}`, { headers: { Authorization: `Bearer ${token}` } });

export const createPlan = (data, token) => 
  api.post('/api/plans', data, { headers: { Authorization: `Bearer ${token}` } });

export const updatePlan = (id, data, token) => 
  api.put(`/api/plans/${id}`, data, { headers: { Authorization: `Bearer ${token}` } });

export const deletePlan = (id, token) => 
  api.delete(`/api/plans/${id}`, { headers: { Authorization: `Bearer ${token}` } });

// ============ MEMBERSHIPS ============
export const fetchMemberships = (token) => 
  api.get('/api/memberships', { headers: { Authorization: `Bearer ${token}` } });

export const fetchMembershipsByCustomer = (customerId, token) => 
  api.get(`/api/memberships/customer/${customerId}`, { headers: { Authorization: `Bearer ${token}` } });

export const startMembership = (customerId, planId, token) => 
  api.post(`/api/memberships/start?customerId=${customerId}&planId=${planId}`, {}, { headers: { Authorization: `Bearer ${token}` } });

export const freezeMembership = (id, token) => 
  api.post(`/api/memberships/${id}/freeze`, {}, { headers: { Authorization: `Bearer ${token}` } });

export const extendMembership = (id, months, token) => 
  api.post(`/api/memberships/${id}/extend?months=${months}`, {}, { headers: { Authorization: `Bearer ${token}` } });

// ============ VISITS ============
export const fetchVisits = (customerId, token) => 
  api.get(`/api/visits/customer/${customerId}`, { headers: { Authorization: `Bearer ${token}` } });

export const recordVisit = (customerId, token) => 
  api.post(`/api/visits/customer/${customerId}/record`, {}, { headers: { Authorization: `Bearer ${token}` } });

// ============ EXPENSES ============
export const fetchExpenses = (token) => 
  api.get('/api/expenses', { headers: { Authorization: `Bearer ${token}` } });

export const fetchExpense = (id, token) => 
  api.get(`/api/expenses/${id}`, { headers: { Authorization: `Bearer ${token}` } });

export const createExpense = (data, token) => 
  api.post('/api/expenses', data, { headers: { Authorization: `Bearer ${token}` } });

export const updateExpense = (id, data, token) => 
  api.put(`/api/expenses/${id}`, data, { headers: { Authorization: `Bearer ${token}` } });

export const deleteExpense = (id, token) => 
  api.delete(`/api/expenses/${id}`, { headers: { Authorization: `Bearer ${token}` } });

// ============ REMINDERS ============
export const fetchReminders = (token) => 
  api.get('/api/reminders/upcoming', { headers: { Authorization: `Bearer ${token}` } });

export const createReminder = (data, token) => 
  api.post('/api/reminders', data, { headers: { Authorization: `Bearer ${token}` } });

export const markReminderCompleted = (id, token) => 
  api.post(`/api/reminders/${id}/complete`, {}, { headers: { Authorization: `Bearer ${token}` } });

// ============ FINANCE ============
export const fetchFinanceSummary = (year, token) => 
  api.get(`/api/finance/monthly/${year}`, { headers: { Authorization: `Bearer ${token}` } });

export default api;
