import React from "react";
import { Routes, Route, Navigate } from "react-router-dom";
import LoginPage from "./pages/auth/LoginPage";
import PrivateRoute from "./components/auth/PrivateRoute";
import PublicLayout from "./layouts/PublicLayout";
import PrivateLayout from "./layouts/PrivateLayout";
import CourseLayout from "./layouts/CourseLayout";
import LandingPage from "./pages/home/LandingPage";
import HomePage from "./pages/home/HomePage";
import CourseCreatePage from "./pages/courseManagement/CourseCreatePage";
import { useAuth } from "./contexts/AuthContext";
import MyCoursesPage from "./pages/CourseList/CoursePage";

// Placeholder components - replace with actual components
const Dashboard = () => {
  const { user, logout } = useAuth();
  
  return (
    <div className="min-h-screen bg-gray-50 p-8">
      <div className="max-w-4xl mx-auto">
        <div className="bg-white rounded-lg shadow-lg p-6">
          <div className="flex justify-between items-center mb-6">
            <h1 className="text-3xl font-bold">Dashboard</h1>
            <button
              onClick={logout}
              className="px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 transition-colors"
            >
              Logout
            </button>
          </div>
          <div className="space-y-4">
            <div>
              <p className="text-gray-600">Welcome back!</p>
              <p className="text-xl font-semibold">{user?.fullName || user?.email}</p>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div className="p-4 bg-blue-50 rounded-lg">
                <p className="text-sm text-gray-600">Email</p>
                <p className="font-medium">{user?.email}</p>
              </div>
              <div className="p-4 bg-green-50 rounded-lg">
                <p className="text-sm text-gray-600">Role</p>
                <p className="font-medium">{user?.role || 'User'}</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

function App() {
  const { isAuthenticated, isLoading } = useAuth();

  if (isLoading) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <div className="animate-spin rounded-full h-12 w-12 border-t-2 border-b-2 border-black"></div>
      </div>
    );
  }

  return (
    <Routes>
      {/* Landing (public) */}
      <Route element={<PublicLayout />}>
          <Route path="/" element={<LandingPage />} />
      </Route>

      {/* Login */}
      <Route
        path="/login"
        element={
          isAuthenticated 
            ? <Navigate to="/home" replace />
            : <LoginPage />
        }
      />

      {/* Private pages */}
      <Route element={<PrivateLayout />}>
          <Route path="/home" element={<HomePage />} />
          <Route path="/dashboard" element={
              <PrivateRoute>
                <Dashboard />
              </PrivateRoute>
          }/>
      </Route>

      {/* Course pages */}
      <Route element={<CourseLayout />}>
          <Route path="/courses/create" element={<CourseCreatePage />} />
      </Route>


 <Route path="/my-courses" element={<MyCoursesPage />} />
      {/* Default route */}
      <Route 
        path="/" 
        element={
          isAuthenticated ? <Navigate to="/dashboard" replace /> : <Navigate to="/login" replace />
        } 
      />
      
      {/* 404 route */}
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>

  );
}

export default App;

