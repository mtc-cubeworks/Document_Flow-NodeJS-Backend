import { useState } from 'react';
import { useAuth } from '../../contexts/AuthContext';
import {
  FileText,
  DollarSign,
  CreditCard,
  CheckSquare,
  Users,
  Settings,
  LogOut,
  Menu,
  X,
  Home,
  RefreshCw,
  Package,
  Plane,
  Banknote,
} from 'lucide-react';

interface DashboardLayoutProps {
  children: React.ReactNode;
  currentView: string;
  onViewChange: (view: string) => void;
}

export default function DashboardLayout({
  children,
  currentView,
  onViewChange,
}: DashboardLayoutProps) {
  const { profile, signOut } = useAuth();
  const [sidebarOpen, setSidebarOpen] = useState(false);

  const navigation = [
    { name: 'Dashboard', icon: Home, view: 'dashboard' },
    { name: 'Requisition Slips', icon: FileText, view: 'requisitions' },
    { name: 'Payment Requests', icon: DollarSign, view: 'payments' },
    { name: 'Adjustment Requests', icon: RefreshCw, view: 'adjustments' },
    { name: 'Material Issuance', icon: Package, view: 'materials' },
    { name: 'Personnel Requests', icon: Users, view: 'personnel' },
    { name: 'Plane Tickets', icon: Plane, view: 'plane-tickets' },
    { name: 'Cash Advances', icon: Banknote, view: 'cash-advances' },
    { name: 'Check Vouchers', icon: CheckSquare, view: 'vouchers' },
    { name: 'Checks', icon: CreditCard, view: 'checks' },
    { name: 'Other Requests', icon: FileText, view: 'other-requests' },
    { name: 'System Settings', icon: Settings, view: 'admin' },
  ];

  const handleSignOut = async () => {
    try {
      await signOut();
    } catch (error) {
      console.error('Error signing out:', error);
    }
  };

  return (
    <div className="min-h-screen bg-slate-50">
      <div className="lg:hidden fixed top-0 left-0 right-0 z-50 bg-white border-b border-slate-200 px-4 py-3 flex items-center justify-between">
        <div className="flex items-center gap-3">
          <div className="w-8 h-8 bg-slate-900 rounded-lg flex items-center justify-center">
            <span className="text-sm font-bold text-white">DF</span>
          </div>
          <span className="font-bold text-slate-900">Document Flow</span>
        </div>
        <button
          onClick={() => setSidebarOpen(!sidebarOpen)}
          className="p-2 rounded-lg hover:bg-slate-100"
        >
          {sidebarOpen ? <X size={24} /> : <Menu size={24} />}
        </button>
      </div>

      <div
        className={`fixed inset-0 bg-slate-900/50 z-40 lg:hidden transition-opacity ${
          sidebarOpen ? 'opacity-100' : 'opacity-0 pointer-events-none'
        }`}
        onClick={() => setSidebarOpen(false)}
      />

      <aside
        className={`fixed top-0 left-0 bottom-0 w-72 bg-white border-r border-slate-200 z-50 transform transition-transform lg:translate-x-0 ${
          sidebarOpen ? 'translate-x-0' : '-translate-x-full'
        }`}
      >
        <div className="h-full flex flex-col">
          <div className="p-6 border-b border-slate-200">
            <div className="flex items-center gap-3">
              <div className="w-10 h-10 bg-slate-900 rounded-xl flex items-center justify-center">
                <span className="text-lg font-bold text-white">DF</span>
              </div>
              <div>
                <h1 className="font-bold text-slate-900">Document Flow</h1>
                <p className="text-xs text-slate-600">System Management</p>
              </div>
            </div>
          </div>

          <div className="flex-1 overflow-y-auto p-4">
            <nav className="space-y-1">
              {navigation.map((item) => {
                const Icon = item.icon;
                const isActive = currentView === item.view;
                return (
                  <button
                    key={item.view}
                    onClick={() => {
                      onViewChange(item.view);
                      setSidebarOpen(false);
                    }}
                    className={`w-full flex items-center gap-3 px-4 py-3 rounded-lg text-left transition-colors ${
                      isActive
                        ? 'bg-slate-900 text-white'
                        : 'text-slate-700 hover:bg-slate-100'
                    }`}
                  >
                    <Icon size={20} />
                    <span className="font-medium">{item.name}</span>
                  </button>
                );
              })}
            </nav>
          </div>

          <div className="p-4 border-t border-slate-200">
            <div className="bg-slate-50 rounded-lg p-4 mb-3">
              <div className="flex items-center gap-3">
                <div className="w-10 h-10 bg-slate-900 rounded-lg flex items-center justify-center">
                  <span className="text-sm font-bold text-white">
                    {profile?.first_name?.[0]}
                    {profile?.last_name?.[0]}
                  </span>
                </div>
                <div className="flex-1 min-w-0">
                  <p className="font-medium text-slate-900 truncate">
                    {profile?.first_name} {profile?.last_name}
                  </p>
                  <p className="text-xs text-slate-600 truncate">{profile?.role}</p>
                </div>
              </div>
            </div>
            <button
              onClick={handleSignOut}
              className="w-full flex items-center gap-3 px-4 py-2.5 rounded-lg text-red-600 hover:bg-red-50 transition-colors"
            >
              <LogOut size={20} />
              <span className="font-medium">Sign Out</span>
            </button>
          </div>
        </div>
      </aside>

      <div className="lg:pl-72">
        <main className="p-4 lg:p-8 pt-20 lg:pt-8">{children}</main>
      </div>
    </div>
  );
}
