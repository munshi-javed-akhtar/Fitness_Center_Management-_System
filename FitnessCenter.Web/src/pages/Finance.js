import React, { useEffect, useState } from 'react';
import { fetchFinanceSummary } from '../services/api';
import { Alert } from '../components/FormComponents';

/**
 * Simple bar chart component (using Canvas/SVG-free approach with CSS).
 * For production, integrate Chart.js or Recharts library.
 */
const SimpleChart = ({ data, title, yAxisLabel }) => {
  const maxValue = Math.max(...data.map(d => d.value), 1);
  const minHeight = 40;

  return (
    <div className="card mb-4">
      <div className="card-header">
        <h5 className="mb-0">{title}</h5>
      </div>
      <div className="card-body">
        <div style={{ display: 'flex', alignItems: 'flex-end', height: '300px', gap: '8px', borderLeft: '2px solid #ccc', paddingLeft: '10px' }}>
          {data.map((item, idx) => (
            <div key={idx} style={{ flex: 1, textAlign: 'center' }}>
              <div
                style={{
                  height: Math.max((item.value / maxValue) * 250, minHeight),
                  backgroundColor: item.color || '#007bff',
                  marginBottom: '10px',
                  borderRadius: '4px 4px 0 0',
                  position: 'relative'
                }}
                title={`${item.label}: ${item.value.toFixed(2)}`}
              ></div>
              <small style={{ fontSize: '12px', wordBreak: 'break-word' }}>{item.label}</small>
            </div>
          ))}
        </div>
        <small className="text-muted d-block mt-3">{yAxisLabel}</small>
      </div>
    </div>
  );
};

/**
 * KPI Card component for displaying key metrics.
 */
const KPICard = ({ title, value, subtitle, trend, icon }) => {
  const trendColor = trend > 0 ? 'text-success' : trend < 0 ? 'text-danger' : 'text-muted';
  
  return (
    <div className="card mb-4" style={{ background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)', color: 'white' }}>
      <div className="card-body">
        <div className="d-flex justify-content-between align-items-start">
          <div>
            <p className="card-text mb-2" style={{ opacity: 0.9 }}>{title}</p>
            <h4 className="mb-1">${value.toFixed(2)}</h4>
            {subtitle && <small style={{ opacity: 0.85 }}>{subtitle}</small>}
          </div>
          {icon && <span style={{ fontSize: '2em', opacity: 0.7 }}>{icon}</span>}
        </div>
        {trend !== undefined && (
          <div className={trendColor} style={{ marginTop: '10px', fontSize: '0.9em' }}>
            {trend > 0 ? '↑' : trend < 0 ? '↓' : '→'} {Math.abs(trend).toFixed(1)}%
          </div>
        )}
      </div>
    </div>
  );
};

export default function Finance() {
  const [year, setYear] = useState(new Date().getFullYear());
  const [summaries, setSummaries] = useState([]);
  const [kpis, setKpis] = useState(null);
  const [alertMessage, setAlertMessage] = useState('');
  const [alertType, setAlertType] = useState('info');
  const [isLoading, setIsLoading] = useState(true);

  const token = localStorage.getItem('fc_token');

  const loadData = async () => {
    try {
      setIsLoading(true);
      const res = await fetchFinanceSummary(year, token);
      setSummaries(res.data);

      // Calculate KPIs manually (or fetch from API endpoint)
      const totalRevenue = res.data.reduce((sum, s) => sum + s.revenue, 0);
      const totalExpenses = res.data.reduce((sum, s) => sum + s.expenses, 0);
      const totalProfit = res.data.reduce((sum, s) => sum + s.profit, 0);
      const avgRevenue = totalRevenue / 12;
      const avgExpenses = totalExpenses / 12;

      setKpis({
        totalRevenue,
        totalExpenses,
        totalProfit,
        profitMargin: totalRevenue > 0 ? ((totalProfit / totalRevenue) * 100).toFixed(2) : 0,
        avgMonthlyRevenue: avgRevenue,
        trend: res.data.length >= 2 ? calculateTrend(res.data) : 0
      });
    } catch (error) {
      setAlertMessage('Failed to load financial data');
      setAlertType('danger');
    } finally {
      setIsLoading(false);
    }
  };

  const calculateTrend = (data) => {
    if (data.length < 2) return 0;
    const firstHalf = data.slice(0, 6).reduce((sum, s) => sum + s.revenue, 0) / 6;
    const secondHalf = data.slice(6).reduce((sum, s) => sum + s.revenue, 0) / 6;
    return firstHalf > 0 ? ((secondHalf - firstHalf) / firstHalf) * 100 : 0;
  };

  useEffect(() => {
    if (!token) return;
    loadData();
  }, [token, year]);

  if (isLoading) return <div className="spinner-border">Loading...</div>;

  const monthNames = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
  
  const revenueChartData = summaries.map((s, idx) => ({
    label: monthNames[idx],
    value: s.revenue,
    color: '#28a745'
  }));

  const expenseChartData = summaries.map((s, idx) => ({
    label: monthNames[idx],
    value: s.expenses,
    color: '#dc3545'
  }));

  const profitChartData = summaries.map((s, idx) => ({
    label: monthNames[idx],
    value: s.profit,
    color: s.profit >= 0 ? '#007bff' : '#ffc107'
  }));

  return (
    <div>
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h2>Finance Dashboard</h2>
        <div className="d-flex gap-2">
          <input
            type="number"
            className="form-control"
            style={{ width: '120px' }}
            value={year}
            onChange={(e) => setYear(parseInt(e.target.value))}
            min="2020"
            max={new Date().getFullYear() + 1}
          />
          <button className="btn btn-primary" onClick={loadData}>
            Refresh
          </button>
          <a
            href={`http://localhost:5000/api/finance/export/csv?year=${year}`}
            className="btn btn-success"
            download
          >
            Download CSV
          </a>
          <a
            href={`http://localhost:5000/api/finance/export/json?year=${year}`}
            className="btn btn-info"
            download
          >
            Download JSON
          </a>
        </div>
      </div>

      <Alert
        type={alertType}
        message={alertMessage}
        onClose={() => setAlertMessage('')}
      />

      {/* KPI Row */}
      {kpis && (
        <div className="row mb-4">
          <div className="col-md-6 col-lg-3">
            <KPICard
              title="Total Revenue"
              value={kpis.totalRevenue}
              subtitle={`Avg: $${kpis.avgMonthlyRevenue.toFixed(0)}/mo`}
              trend={kpis.trend}
              icon="💰"
            />
          </div>
          <div className="col-md-6 col-lg-3">
            <KPICard
              title="Total Expenses"
              value={kpis.totalExpenses}
              subtitle={`${((kpis.totalExpenses / kpis.totalRevenue) * 100).toFixed(1)}% of revenue`}
              icon="💸"
            />
          </div>
          <div className="col-md-6 col-lg-3">
            <KPICard
              title="Net Profit"
              value={kpis.totalProfit}
              subtitle={`Margin: ${kpis.profitMargin}%`}
              trend={kpis.trend}
              icon="📈"
            />
          </div>
          <div className="col-md-6 col-lg-3">
            <div className="card mb-4" style={{ background: 'linear-gradient(135deg, #f093fb 0%, #f5576c 100%)', color: 'white' }}>
              <div className="card-body">
                <p className="card-text mb-2" style={{ opacity: 0.9 }}>Profit Margin</p>
                <h4 className="mb-0">{kpis.profitMargin}%</h4>
              </div>
            </div>
          </div>
        </div>
      )}

      {/* Charts Row */}
      <div className="row">
        <div className="col-lg-6">
          <SimpleChart
            data={revenueChartData}
            title="Monthly Revenue"
            yAxisLabel="Revenue ($)"
          />
        </div>
        <div className="col-lg-6">
          <SimpleChart
            data={expenseChartData}
            title="Monthly Expenses"
            yAxisLabel="Expenses ($)"
          />
        </div>
      </div>

      <div className="row">
        <div className="col-lg-12">
          <SimpleChart
            data={profitChartData}
            title="Monthly Profit"
            yAxisLabel="Profit ($)"
          />
        </div>
      </div>

      {/* Detailed Table */}
      <div className="card">
        <div className="card-header">
          <h5 className="mb-0">Detailed Monthly Breakdown</h5>
        </div>
        <div className="table-responsive">
          <table className="table table-hover mb-0">
            <thead className="table-light">
              <tr>
                <th>Month</th>
                <th>Revenue</th>
                <th>Expenses</th>
                <th>Profit</th>
                <th>Margin %</th>
              </tr>
            </thead>
            <tbody>
              {summaries.map((s, idx) => (
                <tr key={idx}>
                  <td><strong>{monthNames[idx]}</strong></td>
                  <td className="text-success">${s.revenue.toFixed(2)}</td>
                  <td className="text-danger">${s.expenses.toFixed(2)}</td>
                  <td className={s.profit >= 0 ? 'text-primary' : 'text-warning'}>
                    ${s.profit.toFixed(2)}
                  </td>
                  <td>
                    {s.revenue > 0 ? ((s.profit / s.revenue) * 100).toFixed(1) : 0}%
                  </td>
                </tr>
              ))}
              <tr style={{ backgroundColor: '#f8f9fa', fontWeight: 'bold' }}>
                <td>TOTAL</td>
                <td className="text-success">
                  ${summaries.reduce((sum, s) => sum + s.revenue, 0).toFixed(2)}
                </td>
                <td className="text-danger">
                  ${summaries.reduce((sum, s) => sum + s.expenses, 0).toFixed(2)}
                </td>
                <td className="text-primary">
                  ${summaries.reduce((sum, s) => sum + s.profit, 0).toFixed(2)}
                </td>
                <td>
                  {kpis ? `${kpis.profitMargin}%` : '0%'}
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
