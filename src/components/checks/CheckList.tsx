import { useEffect, useState } from 'react';
import { CreditCard } from 'lucide-react';
import { Check } from '../../types';
import { getChecks, disburseCheck } from '../../services/paymentService';
import { useAuth } from '../../contexts/AuthContext';

export default function CheckList() {
  const { profile } = useAuth();
  const [checks, setChecks] = useState<Check[]>([]);
  const [loading, setLoading] = useState(true);
  const [receivedBy, setReceivedBy] = useState<{ [key: string]: string }>({});

  useEffect(() => {
    loadChecks();
  }, []);

  const loadChecks = async () => {
    try {
      const data = await getChecks();
      setChecks(data);
    } catch (error) {
      console.error('Error loading checks:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleDisburse = async (id: string) => {
    const recipient = receivedBy[id];
    if (!recipient?.trim()) {
      alert('Please enter recipient name');
      return;
    }

    try {
      await disburseCheck(id, recipient);
      loadChecks();
      setReceivedBy({ ...receivedBy, [id]: '' });
    } catch (error: any) {
      alert(error.message || 'Failed to disburse check');
    }
  };

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      ISSUED: 'bg-blue-100 text-blue-700',
      DISBURSED: 'bg-green-100 text-green-700',
      CLEARED: 'bg-emerald-100 text-emerald-700',
      CANCELLED: 'bg-red-100 text-red-700',
      VOIDED: 'bg-gray-100 text-gray-700',
    };
    return colors[status] || 'bg-slate-100 text-slate-700';
  };

  const canDisburse = profile?.role && ['FINANCE_STAFF', 'ADMIN'].includes(profile.role);

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-slate-600">Loading checks...</div>
      </div>
    );
  }

  return (
    <div>
      <div className="mb-6">
        <h1 className="text-3xl font-bold text-slate-900">Checks</h1>
        <p className="text-slate-600 mt-1">Manage check issuance and disbursement</p>
      </div>

      <div className="bg-white rounded-xl border border-slate-200">
        {checks.length === 0 ? (
          <div className="p-12 text-center">
            <CreditCard className="mx-auto text-slate-300 mb-4" size={48} />
            <p className="text-slate-600">No checks found</p>
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead className="bg-slate-50 border-b border-slate-200">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Check Number
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Payee
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Amount
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Issue Date
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Bank
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Status
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-200">
                {checks.map((check) => (
                  <tr key={check.id} className="hover:bg-slate-50 transition-colors">
                    <td className="px-6 py-4 whitespace-nowrap font-medium text-slate-900">
                      {check.check_number}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-slate-600">
                      {check.payee}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap font-medium text-slate-900">
                      ${check.amount.toFixed(2)}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-slate-600">
                      {new Date(check.issue_date).toLocaleDateString()}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-slate-600">
                      {check.bank_account?.bank_name}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <span
                        className={`px-3 py-1 rounded-full text-xs font-medium ${getStatusColor(
                          check.status
                        )}`}
                      >
                        {check.status}
                      </span>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      {check.status === 'ISSUED' && canDisburse && (
                        <div className="flex gap-2 items-center">
                          <input
                            type="text"
                            value={receivedBy[check.id] || ''}
                            onChange={(e) =>
                              setReceivedBy({ ...receivedBy, [check.id]: e.target.value })
                            }
                            placeholder="Received by"
                            className="px-2 py-1 text-sm border border-slate-300 rounded"
                          />
                          <button
                            onClick={() => handleDisburse(check.id)}
                            className="px-3 py-1.5 bg-green-600 text-white text-sm rounded-lg hover:bg-green-700 transition-colors whitespace-nowrap"
                          >
                            Disburse
                          </button>
                        </div>
                      )}
                      {check.status === 'DISBURSED' && (
                        <span className="text-sm text-slate-600">
                          By: {check.received_by}
                        </span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}
