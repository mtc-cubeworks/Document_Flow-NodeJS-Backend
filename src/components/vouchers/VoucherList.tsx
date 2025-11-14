import { useEffect, useState } from 'react';
import { CheckSquare, CheckCircle } from 'lucide-react';
import { CheckVoucher } from '../../types';
import { getCheckVouchers, verifyCheckVoucher, approveCheckVoucher } from '../../services/paymentService';
import { useAuth } from '../../contexts/AuthContext';

export default function VoucherList() {
  const { profile } = useAuth();
  const [vouchers, setVouchers] = useState<CheckVoucher[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadVouchers();
  }, []);

  const loadVouchers = async () => {
    try {
      const data = await getCheckVouchers();
      setVouchers(data);
    } catch (error) {
      console.error('Error loading check vouchers:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleVerify = async (id: string) => {
    try {
      await verifyCheckVoucher(id);
      loadVouchers();
    } catch (error: any) {
      alert(error.message || 'Failed to verify check voucher');
    }
  };

  const handleApprove = async (id: string) => {
    try {
      await approveCheckVoucher(id);
      loadVouchers();
    } catch (error: any) {
      alert(error.message || 'Failed to approve check voucher');
    }
  };

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      GENERATED: 'bg-blue-100 text-blue-700',
      VERIFIED: 'bg-yellow-100 text-yellow-700',
      APPROVED: 'bg-green-100 text-green-700',
      CANCELLED: 'bg-red-100 text-red-700',
    };
    return colors[status] || 'bg-slate-100 text-slate-700';
  };

  const canVerify = profile?.role && ['ACCOUNTING_HEAD', 'ADMIN'].includes(profile.role);
  const canApprove = profile?.role && ['ADMIN', 'SYSTEM_ADMIN'].includes(profile.role);

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-slate-600">Loading check vouchers...</div>
      </div>
    );
  }

  return (
    <div>
      <div className="mb-6">
        <h1 className="text-3xl font-bold text-slate-900">Check Vouchers</h1>
        <p className="text-slate-600 mt-1">Review and approve check vouchers</p>
      </div>

      <div className="bg-white rounded-xl border border-slate-200">
        {vouchers.length === 0 ? (
          <div className="p-12 text-center">
            <CheckSquare className="mx-auto text-slate-300 mb-4" size={48} />
            <p className="text-slate-600">No check vouchers found</p>
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead className="bg-slate-50 border-b border-slate-200">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    CV Number
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    RFP Number
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Amount
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-slate-600 uppercase">
                    Prepared By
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
                {vouchers.map((voucher) => (
                  <tr key={voucher.id} className="hover:bg-slate-50 transition-colors">
                    <td className="px-6 py-4 whitespace-nowrap font-medium text-slate-900">
                      {voucher.cv_number}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-slate-600">
                      {voucher.rfp?.rfp_number}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap font-medium text-slate-900">
                      ${voucher.amount.toFixed(2)}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-slate-600">
                      {voucher.prepared_by?.first_name} {voucher.prepared_by?.last_name}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <span
                        className={`px-3 py-1 rounded-full text-xs font-medium ${getStatusColor(
                          voucher.status
                        )}`}
                      >
                        {voucher.status}
                      </span>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="flex gap-2">
                        {voucher.status === 'GENERATED' && canVerify && (
                          <button
                            onClick={() => handleVerify(voucher.id)}
                            className="px-3 py-1.5 bg-yellow-600 text-white text-sm rounded-lg hover:bg-yellow-700 transition-colors"
                          >
                            Verify
                          </button>
                        )}
                        {voucher.status === 'VERIFIED' && canApprove && (
                          <button
                            onClick={() => handleApprove(voucher.id)}
                            className="px-3 py-1.5 bg-green-600 text-white text-sm rounded-lg hover:bg-green-700 transition-colors flex items-center gap-1"
                          >
                            <CheckCircle size={16} />
                            Approve
                          </button>
                        )}
                      </div>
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
