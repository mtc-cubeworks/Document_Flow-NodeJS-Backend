import { useState } from 'react';
import { AuthProvider, useAuth } from './contexts/AuthContext';
import AuthForm from './components/auth/AuthForm';
import DashboardLayout from './components/layout/DashboardLayout';
import DashboardHome from './components/dashboard/DashboardHome';
import RequisitionList from './components/requisitions/RequisitionList';
import CreateRequisition from './components/requisitions/CreateRequisition';
import RequisitionDetails from './components/requisitions/RequisitionDetails';
import PaymentList from './components/payments/PaymentList';
import CreatePayment from './components/payments/CreatePayment';
import PaymentDetails from './components/payments/PaymentDetails';
import AdjustmentList from './components/adjustments/AdjustmentList';
import CreateAdjustment from './components/adjustments/CreateAdjustment';
import AdjustmentDetails from './components/adjustments/AdjustmentDetails';
import MaterialIssuanceList from './components/materials/MaterialIssuanceList';
import CreateMaterialIssuance from './components/materials/CreateMaterialIssuance';
import MaterialIssuanceDetails from './components/materials/MaterialIssuanceDetails';
import PersonnelRequestList from './components/personnel/PersonnelRequestList';
import CreatePersonnelRequest from './components/personnel/CreatePersonnelRequest';
import PersonnelRequestDetails from './components/personnel/PersonnelRequestDetails';
import PlaneTicketRequestList from './components/plane-tickets/PlaneTicketRequestList';
import CreatePlaneTicketRequest from './components/plane-tickets/CreatePlaneTicketRequest';
import PlaneTicketRequestDetails from './components/plane-tickets/PlaneTicketRequestDetails';
import CashAdvanceList from './components/cash-advances/CashAdvanceList';
import CreateCashAdvance from './components/cash-advances/CreateCashAdvance';
import CashAdvanceDetails from './components/cash-advances/CashAdvanceDetails';
import VoucherList from './components/vouchers/VoucherList';
import CheckList from './components/checks/CheckList';
import UserManagement from './components/admin/UserManagement';
import DepartmentManagement from './components/admin/DepartmentManagement';
import BankAccountManagement from './components/admin/BankAccountManagement';
import RolePermissionManagement from './components/admin/RolePermissionManagement';

function AppContent() {
  const { user, profile, loading } = useAuth();
  const [currentView, setCurrentView] = useState('dashboard');
  const [subView, setSubView] = useState<string | null>(null);
  const [selectedId, setSelectedId] = useState<string | null>(null);

  console.log('App render - loading:', loading, 'user:', !!user, 'profile:', !!profile);

  if (loading) {
    return (
      <div className="min-h-screen bg-slate-50 flex items-center justify-center">
        <div className="text-slate-600">Loading...</div>
      </div>
    );
  }

  if (!user || !profile) {
    return <AuthForm />;
  }

  const handleViewChange = (view: string) => {
    setCurrentView(view);
    setSubView(null);
    setSelectedId(null);
  };

  const renderContent = () => {
    if (currentView === 'dashboard') {
      return <DashboardHome />;
    }

    if (currentView === 'requisitions') {
      if (subView === 'create') {
        return (
          <CreateRequisition
            onBack={() => setSubView(null)}
            onSuccess={() => {
              setSubView(null);
            }}
          />
        );
      }
      if (subView === 'details' && selectedId) {
        return (
          <RequisitionDetails
            requisitionId={selectedId}
            onBack={() => {
              setSubView(null);
              setSelectedId(null);
            }}
          />
        );
      }
      return (
        <RequisitionList
          onCreateNew={() => setSubView('create')}
          onViewDetails={(id) => {
            setSelectedId(id);
            setSubView('details');
          }}
        />
      );
    }

    if (currentView === 'payments') {
      if (subView === 'create') {
        return (
          <CreatePayment
            onBack={() => setSubView(null)}
            onSuccess={() => {
              setSubView(null);
            }}
          />
        );
      }
      if (subView === 'details' && selectedId) {
        return (
          <PaymentDetails
            paymentId={selectedId}
            onBack={() => {
              setSubView(null);
              setSelectedId(null);
            }}
          />
        );
      }
      return (
        <PaymentList
          onCreateNew={() => setSubView('create')}
          onViewDetails={(id) => {
            setSelectedId(id);
            setSubView('details');
          }}
        />
      );
    }

    if (currentView === 'adjustments') {
      if (subView === 'create') {
        return (
          <CreateAdjustment
            onBack={() => setSubView(null)}
            onSuccess={() => {
              setSubView(null);
            }}
          />
        );
      }
      if (subView === 'details' && selectedId) {
        return (
          <AdjustmentDetails
            adjustmentId={selectedId}
            onBack={() => {
              setSubView(null);
              setSelectedId(null);
            }}
          />
        );
      }
      return (
        <AdjustmentList
          onCreateNew={() => setSubView('create')}
          onViewDetails={(id) => {
            setSelectedId(id);
            setSubView('details');
          }}
        />
      );
    }

    if (currentView === 'materials') {
      if (subView === 'create') {
        return (
          <CreateMaterialIssuance
            onBack={() => setSubView(null)}
            onSuccess={() => {
              setSubView(null);
            }}
          />
        );
      }
      if (subView === 'details' && selectedId) {
        return (
          <MaterialIssuanceDetails
            slipId={selectedId}
            onBack={() => {
              setSubView(null);
              setSelectedId(null);
            }}
          />
        );
      }
      return (
        <MaterialIssuanceList
          onCreateNew={() => setSubView('create')}
          onViewDetails={(id) => {
            setSelectedId(id);
            setSubView('details');
          }}
        />
      );
    }

    if (currentView === 'personnel') {
      if (subView === 'create') {
        return (
          <CreatePersonnelRequest
            onBack={() => setSubView(null)}
            onSuccess={() => {
              setSubView(null);
            }}
          />
        );
      }
      if (subView === 'details' && selectedId) {
        return (
          <PersonnelRequestDetails
            requestId={selectedId}
            onBack={() => {
              setSubView(null);
              setSelectedId(null);
            }}
          />
        );
      }
      return (
        <PersonnelRequestList
          onCreateNew={() => setSubView('create')}
          onViewDetails={(id) => {
            setSelectedId(id);
            setSubView('details');
          }}
        />
      );
    }

    if (currentView === 'plane-tickets') {
      if (subView === 'create') {
        return (
          <CreatePlaneTicketRequest
            onBack={() => setSubView(null)}
            onSuccess={() => {
              setSubView(null);
            }}
          />
        );
      }
      if (subView === 'details' && selectedId) {
        return (
          <PlaneTicketRequestDetails
            requestId={selectedId}
            onBack={() => {
              setSubView(null);
              setSelectedId(null);
            }}
          />
        );
      }
      return (
        <PlaneTicketRequestList
          onCreateNew={() => setSubView('create')}
          onViewDetails={(id) => {
            setSelectedId(id);
            setSubView('details');
          }}
        />
      );
    }

    if (currentView === 'cash-advances') {
      if (subView === 'create') {
        return (
          <CreateCashAdvance
            onBack={() => setSubView(null)}
            onSuccess={() => {
              setSubView(null);
            }}
          />
        );
      }
      if (subView === 'details' && selectedId) {
        return (
          <CashAdvanceDetails
            agreementId={selectedId}
            onBack={() => {
              setSubView(null);
              setSelectedId(null);
            }}
          />
        );
      }
      return (
        <CashAdvanceList
          onCreateNew={() => setSubView('create')}
          onViewDetails={(id) => {
            setSelectedId(id);
            setSubView('details');
          }}
        />
      );
    }

    if (currentView === 'vouchers') {
      return <VoucherList />;
    }

    if (currentView === 'checks') {
      return <CheckList />;
    }

    if (currentView === 'other-requests') {
      return (
        <div className="bg-white rounded-xl border border-slate-200 p-12 text-center">
          <p className="text-slate-600 mb-2">Other Requests Module</p>
          <p className="text-sm text-slate-500">Coming soon...</p>
        </div>
      );
    }

    if (currentView === 'admin') {
      if (subView === 'users') {
        return <UserManagement onBack={() => setSubView(null)} />;
      }
      if (subView === 'departments') {
        return <DepartmentManagement onBack={() => setSubView(null)} />;
      }
      if (subView === 'bank-accounts') {
        return <BankAccountManagement onBack={() => setSubView(null)} />;
      }
      if (subView === 'roles') {
        return <RolePermissionManagement onBack={() => setSubView(null)} />;
      }
      // Admin home - show menu
      return (
        <div>
          <h2 className="text-2xl font-bold text-slate-900 mb-6">System Settings</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
            <button
              onClick={() => setSubView('users')}
              className="bg-white rounded-xl border border-slate-200 p-6 hover:shadow-md transition-shadow text-left"
            >
              <div className="text-lg font-semibold text-slate-900 mb-2">User Management</div>
              <p className="text-sm text-slate-600">Manage users and their roles</p>
            </button>
            <button
              onClick={() => setSubView('departments')}
              className="bg-white rounded-xl border border-slate-200 p-6 hover:shadow-md transition-shadow text-left"
            >
              <div className="text-lg font-semibold text-slate-900 mb-2">
                Department Management
              </div>
              <p className="text-sm text-slate-600">Manage departments and budgets</p>
            </button>
            <button
              onClick={() => setSubView('bank-accounts')}
              className="bg-white rounded-xl border border-slate-200 p-6 hover:shadow-md transition-shadow text-left"
            >
              <div className="text-lg font-semibold text-slate-900 mb-2">
                Bank Accounts
              </div>
              <p className="text-sm text-slate-600">Manage company bank accounts</p>
            </button>
            <button
              onClick={() => setSubView('roles')}
              className="bg-white rounded-xl border border-slate-200 p-6 hover:shadow-md transition-shadow text-left"
            >
              <div className="text-lg font-semibold text-slate-900 mb-2">
                Roles & Permissions
              </div>
              <p className="text-sm text-slate-600">View role hierarchies and permissions</p>
            </button>
          </div>
        </div>
      );
    }

    return <DashboardHome />;
  };

  return (
    <DashboardLayout currentView={currentView} onViewChange={handleViewChange}>
      {renderContent()}
    </DashboardLayout>
  );
}

function App() {
  return (
    <AuthProvider>
      <AppContent />
    </AuthProvider>
  );
}

export default App;
