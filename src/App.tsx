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
import VoucherList from './components/vouchers/VoucherList';
import CheckList from './components/checks/CheckList';

function AppContent() {
  const { user, profile, loading } = useAuth();
  const [currentView, setCurrentView] = useState('dashboard');
  const [subView, setSubView] = useState<string | null>(null);
  const [selectedId, setSelectedId] = useState<string | null>(null);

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
      return (
        <div className="bg-white rounded-xl border border-slate-200 p-12 text-center">
          <p className="text-slate-600 mb-2">User & Department Management</p>
          <p className="text-sm text-slate-500">Coming soon...</p>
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
