import { useEffect, useState } from 'react';
import { FileText, DollarSign, CreditCard, TrendingUp } from 'lucide-react';
import { supabase } from '../../lib/supabase';
import { useAuth } from '../../contexts/AuthContext';

export default function DashboardHome() {
  const { profile } = useAuth();
  const [stats, setStats] = useState({
    requisitions: 0,
    payments: 0,
    checks: 0,
    pending: 0,
  });

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    try {
      const { count: reqCount } = await supabase
        .from('requisition_slips')
        .select('*', { count: 'exact', head: true });

      const { count: payCount } = await supabase
        .from('requisitions_for_payment')
        .select('*', { count: 'exact', head: true });

      const { count: checkCount } = await supabase
        .from('checks')
        .select('*', { count: 'exact', head: true });

      const { count: pendingCount } = await supabase
        .from('requisition_slips')
        .select('*', { count: 'exact', head: true })
        .in('status', ['SUBMITTED', 'PENDING_APPROVAL']);

      setStats({
        requisitions: reqCount || 0,
        payments: payCount || 0,
        checks: checkCount || 0,
        pending: pendingCount || 0,
      });
    } catch (error) {
      console.error('Error loading stats:', error);
    }
  };

  const statCards = [
    {
      name: 'Requisition Slips',
      value: stats.requisitions,
      icon: FileText,
      color: 'bg-blue-500',
    },
    {
      name: 'Payment Requests',
      value: stats.payments,
      icon: DollarSign,
      color: 'bg-green-500',
    },
    {
      name: 'Checks Issued',
      value: stats.checks,
      icon: CreditCard,
      color: 'bg-purple-500',
    },
    {
      name: 'Pending Approvals',
      value: stats.pending,
      icon: TrendingUp,
      color: 'bg-orange-500',
    },
  ];

  return (
    <div>
      <div className="mb-8">
        <h1 className="text-3xl font-bold text-slate-900">Welcome back, {profile?.first_name}!</h1>
        <p className="text-slate-600 mt-2">
          Here's an overview of your document flow system
        </p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
        {statCards.map((stat) => {
          const Icon = stat.icon;
          return (
            <div
              key={stat.name}
              className="bg-white rounded-xl p-6 border border-slate-200 hover:shadow-lg transition-shadow"
            >
              <div className="flex items-center justify-between mb-4">
                <div className={`w-12 h-12 ${stat.color} rounded-lg flex items-center justify-center`}>
                  <Icon className="text-white" size={24} />
                </div>
              </div>
              <p className="text-slate-600 text-sm font-medium mb-1">{stat.name}</p>
              <p className="text-3xl font-bold text-slate-900">{stat.value}</p>
            </div>
          );
        })}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <div className="bg-white rounded-xl p-6 border border-slate-200">
          <h2 className="text-xl font-bold text-slate-900 mb-4">Quick Actions</h2>
          <div className="space-y-3">
            <button className="w-full text-left px-4 py-3 bg-slate-50 hover:bg-slate-100 rounded-lg transition-colors">
              <p className="font-medium text-slate-900">Create Requisition Slip</p>
              <p className="text-sm text-slate-600">Submit a new requisition request</p>
            </button>
            <button className="w-full text-left px-4 py-3 bg-slate-50 hover:bg-slate-100 rounded-lg transition-colors">
              <p className="font-medium text-slate-900">Request Payment</p>
              <p className="text-sm text-slate-600">Create a new payment request</p>
            </button>
            <button className="w-full text-left px-4 py-3 bg-slate-50 hover:bg-slate-100 rounded-lg transition-colors">
              <p className="font-medium text-slate-900">View Pending Approvals</p>
              <p className="text-sm text-slate-600">Review items awaiting approval</p>
            </button>
          </div>
        </div>

        <div className="bg-white rounded-xl p-6 border border-slate-200">
          <h2 className="text-xl font-bold text-slate-900 mb-4">System Information</h2>
          <div className="space-y-4">
            <div>
              <p className="text-sm text-slate-600">Department</p>
              <p className="font-medium text-slate-900">
                {profile?.department?.department_name || 'Not assigned'}
              </p>
            </div>
            <div>
              <p className="text-sm text-slate-600">Position</p>
              <p className="font-medium text-slate-900">{profile?.position}</p>
            </div>
            <div>
              <p className="text-sm text-slate-600">Role</p>
              <p className="font-medium text-slate-900">{profile?.role}</p>
            </div>
            <div>
              <p className="text-sm text-slate-600">Employee ID</p>
              <p className="font-medium text-slate-900">{profile?.employee_id}</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
