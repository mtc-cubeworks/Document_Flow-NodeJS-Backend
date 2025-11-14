import { useState, useEffect } from 'react';
import { CreditCard, Plus, Edit2, XCircle } from 'lucide-react';
import { BankAccount, getBankAccounts } from '../../services/bankAccountService';

interface BankAccountManagementProps {
  onBack: () => void;
}

export default function BankAccountManagement({ onBack }: BankAccountManagementProps) {
  const [accounts, setAccounts] = useState<BankAccount[]>([]);
  const [loading, setLoading] = useState(true);
  const [showCreateModal, setShowCreateModal] = useState(false);

  useEffect(() => {
    loadAccounts();
  }, []);

  const loadAccounts = async () => {
    try {
      const data = await getBankAccounts();
      setAccounts(data);
    } catch (error) {
      console.error('Error loading bank accounts:', error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h2 className="text-2xl font-bold text-slate-900">Bank Account Management</h2>
          <p className="text-slate-600 mt-1">Manage company bank accounts</p>
        </div>
        <button
          onClick={() => setShowCreateModal(true)}
          className="inline-flex items-center gap-2 px-4 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors"
        >
          <Plus size={20} />
          Add Bank Account
        </button>
      </div>

      <div className="bg-white rounded-xl border border-slate-200 overflow-hidden">
        {loading ? (
          <div className="p-8 text-center text-slate-600">Loading bank accounts...</div>
        ) : accounts.length === 0 ? (
          <div className="p-8 text-center text-slate-600">No bank accounts found</div>
        ) : (
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-4 p-6">
            {accounts.map((account) => (
              <div
                key={account.id}
                className="border border-slate-200 rounded-lg p-6 hover:shadow-md transition-shadow"
              >
                <div className="flex items-start justify-between mb-4">
                  <div className="h-12 w-12 rounded-lg bg-blue-100 flex items-center justify-center">
                    <CreditCard size={24} className="text-blue-600" />
                  </div>
                  <div className="flex gap-2">
                    <button className="text-blue-600 hover:text-blue-900">
                      <Edit2 size={16} />
                    </button>
                    <button className="text-red-600 hover:text-red-900">
                      <XCircle size={16} />
                    </button>
                  </div>
                </div>

                <h3 className="text-lg font-semibold text-slate-900 mb-1">
                  {account.bank_name}
                </h3>
                <p className="text-sm text-slate-600 mb-4">{account.account_name}</p>

                <div className="space-y-2 text-sm">
                  <div className="flex justify-between">
                    <span className="text-slate-600">Account Number:</span>
                    <span className="font-mono font-medium text-slate-900">
                      {account.account_number}
                    </span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-slate-600">Branch:</span>
                    <span className="font-medium text-slate-900">
                      {account.branch || '-'}
                    </span>
                  </div>
                  <div className="flex justify-between items-center">
                    <span className="text-slate-600">Status:</span>
                    <span
                      className={`px-2 py-1 text-xs font-medium rounded-full ${
                        account.is_active
                          ? 'bg-green-100 text-green-700'
                          : 'bg-red-100 text-red-700'
                      }`}
                    >
                      {account.is_active ? 'Active' : 'Inactive'}
                    </span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
