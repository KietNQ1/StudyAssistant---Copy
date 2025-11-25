import React, { useState } from 'react';
import { User, Lock, Mail } from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { useNavigate } from 'react-router-dom';
import { RegisterDto } from '../../api/authApi';

const LoginPage: React.FC = () => {
  const { login, register } = useAuth();
  const navigate = useNavigate();
  const [isActive, setIsActive] = useState(false);
  
  // Login form state
  const [loginEmail, setLoginEmail] = useState('');
  const [loginPassword, setLoginPassword] = useState('');
  const [loginError, setLoginError] = useState('');
  const [loginLoading, setLoginLoading] = useState(false);
  
  // Register form state
  const [registerFullName, setRegisterFullName] = useState('');
  const [registerEmail, setRegisterEmail] = useState('');
  const [registerPassword, setRegisterPassword] = useState('');
  const [registerConfirmPassword, setRegisterConfirmPassword] = useState('');
  const [registerError, setRegisterError] = useState('');
  const [registerLoading, setRegisterLoading] = useState(false);

  const handleLogin = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoginError('');
    setLoginLoading(true);

    try {
      await login({
        email: loginEmail,
        password: loginPassword,
      });
      
      // Redirect to dashboard or home page after successful login
      navigate('/dashboard');
    } catch (error: any) {
      console.error('Login error:', error);
      setLoginError(
        error.response?.data?.message || 
        error.message || 
        'Login failed. Please check your credentials.'
      );
    } finally {
      setLoginLoading(false);
    }
  };

  const handleRegisterSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setRegisterError('');

    // Validate passwords match
    if (registerPassword !== registerConfirmPassword) {
      setRegisterError('Passwords do not match');
      return;
    }

    // Validate password length
    if (registerPassword.length < 8) {
      setRegisterError('Password must be at least 8 characters');
      return;
    }

    setRegisterLoading(true);

    try {
      const registrationData: RegisterDto = {
        email: registerEmail,
        password: registerPassword,
        confirmPassword: registerConfirmPassword,
        fullName: registerFullName.trim() || undefined
      };
      
      console.log('Sending registration data:', {
        email: registrationData.email,
        password: '***',
        confirmPassword: '***',
        fullName: registrationData.fullName
      });
      
      await register(registrationData);
      
      // Redirect to dashboard or home page after successful registration
      navigate('/dashboard');
    } catch (error: any) {
      console.error('Registration error:', error);
      console.error('Error response:', error.response?.data);
      console.error('Error status:', error.response?.status);
      
      setRegisterError(
        error.response?.data?.message || 
        error.message || 
        'Registration failed. Please try again.'
      );
    } finally {
      setRegisterLoading(false);
    }
  };

  const handleForgotPassword = () => {
    console.log('Forgot password');
    // TODO: Implement forgot password functionality
  };

  const handleSocialLogin = (provider: string) => {
    console.log(`Login with ${provider}`);
    // TODO: Implement social login
  };

  const toggleMode = () => {
    setIsActive(!isActive);
    // Clear errors when switching modes
    setLoginError('');
    setRegisterError('');
  };

  return (
    <div className="flex items-center justify-center min-h-screen bg-gradient-to-br from-gray-50 to-gray-100 p-4">
      {/* Main Container with sliding effect */}
      <div className={`relative w-full max-w-5xl h-[700px] bg-white shadow-2xl rounded-3xl overflow-hidden transition-all duration-700 ${isActive ? 'active' : ''}`}>
        
        {/* Register Form Container - Left Side */}
        <div className={`absolute top-0 left-0 w-full lg:w-1/2 h-full bg-white flex items-center justify-center p-8 lg:p-12 transition-all duration-700 ${isActive ? 'translate-x-0 opacity-100 z-20 pointer-events-auto lg:delay-700' : '-translate-x-full opacity-0 pointer-events-none z-0'}`}>
          <div className="w-full max-w-sm">
            {/* Register Header with Graduation Cap Icon */}
            <div className="flex items-center justify-center gap-3 mb-8">
              <h2 className="text-5xl font-bold text-black">
                Registration
              </h2>
              <div className="relative">
                <svg className="w-14 h-14" viewBox="0 0 64 64" fill="none" xmlns="http://www.w3.org/2000/svg">
                  <path d="M32 8L4 20L32 32L60 20L32 8Z" fill="black" stroke="black" strokeWidth="2" strokeLinejoin="round"/>
                  <path d="M12 26V38L32 48L52 38V26" fill="black" stroke="black" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"/>
                  <path d="M56 22V32" stroke="black" strokeWidth="2" strokeLinecap="round"/>
                  <circle cx="56" cy="34" r="2" fill="black"/>
                </svg>
              </div>
            </div>

            {/* Error Message */}
            {registerError && (
              <div className="mb-4 p-3 bg-red-100 border border-red-400 text-red-700 rounded-lg text-sm">
                {registerError}
              </div>
            )}

            {/* Register Form */}
            <form onSubmit={handleRegisterSubmit} className="space-y-4">
              {/* Full Name Input */}
              <div className="relative">
                <input
                  type="text"
                  value={registerFullName}
                  onChange={(e) => setRegisterFullName(e.target.value)}
                  placeholder="Full Name (Optional)"
                  className="w-full px-6 py-3.5 bg-gray-100 rounded-full text-base text-gray-800 placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-gray-300 pr-12 transition-all duration-300"
                />
                <User className="absolute right-5 top-1/2 -translate-y-1/2 text-black w-5 h-5" />
              </div>

              {/* Email Input */}
              <div className="relative">
                <input
                  type="email"
                  value={registerEmail}
                  onChange={(e) => setRegisterEmail(e.target.value)}
                  placeholder="Email"
                  className="w-full px-6 py-3.5 bg-gray-100 rounded-full text-base text-gray-800 placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-gray-300 pr-12 transition-all duration-300"
                  required
                />
                <Mail className="absolute right-5 top-1/2 -translate-y-1/2 text-black w-5 h-5" />
              </div>

              {/* Password Input */}
              <div className="relative">
                <input
                  type="password"
                  value={registerPassword}
                  onChange={(e) => setRegisterPassword(e.target.value)}
                  placeholder="Password (min 8 characters)"
                  className="w-full px-6 py-3.5 bg-gray-100 rounded-full text-base text-gray-800 placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-gray-300 pr-12 transition-all duration-300"
                  required
                  minLength={8}
                />
                <Lock className="absolute right-5 top-1/2 -translate-y-1/2 text-black w-5 h-5" />
              </div>

              {/* Confirm Password Input */}
              <div className="relative">
                <input
                  type="password"
                  value={registerConfirmPassword}
                  onChange={(e) => setRegisterConfirmPassword(e.target.value)}
                  placeholder="Confirm Password"
                  className="w-full px-6 py-3.5 bg-gray-100 rounded-full text-base text-gray-800 placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-gray-300 pr-12 transition-all duration-300"
                  required
                />
                <Lock className="absolute right-5 top-1/2 -translate-y-1/2 text-black w-5 h-5" />
              </div>

              {/* Register Button */}
              <div className="flex justify-center pt-4">
                <button
                  type="submit"
                  disabled={registerLoading}
                  className="px-16 py-3.5 bg-black text-white text-lg font-medium rounded-full hover:bg-gray-800 transition-all duration-300 shadow-lg hover:shadow-xl transform hover:scale-105 disabled:opacity-50 disabled:cursor-not-allowed disabled:transform-none"
                >
                  {registerLoading ? 'Registering...' : 'Register'}
                </button>
              </div>
            </form>

            {/* Social Register Options */}
            <div className="mt-6">
              <p className="text-center text-sm text-gray-600 mb-4">or register with social platforms</p>
              <div className="flex justify-center gap-3">
                <button onClick={() => handleSocialLogin('Google')} className="w-12 h-12 flex items-center justify-center border-2 border-black rounded-xl hover:bg-gray-100 transition-all duration-200 transform hover:scale-110" aria-label="Register with Google">
                  <svg className="w-6 h-6" viewBox="0 0 24 24" fill="black">
                    <path d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z"/>
                    <path d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z"/>
                    <path d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z"/>
                    <path d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z"/>
                  </svg>
                </button>
                <button onClick={() => handleSocialLogin('Facebook')} className="w-12 h-12 flex items-center justify-center border-2 border-black rounded-xl hover:bg-gray-100 transition-all duration-200 transform hover:scale-110" aria-label="Register with Facebook">
                  <svg className="w-5 h-5" viewBox="0 0 24 24" fill="black">
                    <path d="M9.101 23.691v-7.98H6.627v-3.667h2.474v-1.58c0-4.085 1.848-5.978 5.858-5.978.401 0 .955.042 1.468.103a8.68 8.68 0 0 1 1.141.195v3.325a8.623 8.623 0 0 0-.653-.036 26.805 26.805 0 0 0-.733-.009c-.707 0-1.259.096-1.675.309a1.686 1.686 0 0 0-.679.622c-.258.42-.374.995-.374 1.752v1.297h3.919l-.386 3.667h-3.533v7.98H9.101z"/>
                  </svg>
                </button>
                <button onClick={() => handleSocialLogin('GitHub')} className="w-12 h-12 flex items-center justify-center border-2 border-black rounded-xl hover:bg-gray-100 transition-all duration-200 transform hover:scale-110" aria-label="Register with GitHub">
                  <svg className="w-5 h-5" viewBox="0 0 24 24" fill="black">
                    <path d="M12 0c-6.626 0-12 5.373-12 12 0 5.302 3.438 9.8 8.207 11.387.599.111.793-.261.793-.577v-2.234c-3.338.726-4.033-1.416-4.033-1.416-.546-1.387-1.333-1.756-1.333-1.756-1.089-.745.083-.729.083-.729 1.205.084 1.839 1.237 1.839 1.237 1.07 1.834 2.807 1.304 3.492.997.107-.775.418-1.305.762-1.604-2.665-.305-5.467-1.334-5.467-5.931 0-1.311.469-2.381 1.236-3.221-.124-.303-.535-1.524.117-3.176 0 0 1.008-.322 3.301 1.23.957-.266 1.983-.399 3.003-.404 1.02.005 2.047.138 3.006.404 2.291-1.552 3.297-1.23 3.297-1.23.653 1.653.242 2.874.118 3.176.77.84 1.235 1.911 1.235 3.221 0 4.609-2.807 5.624-5.479 5.921.43.372.823 1.102.823 2.222v3.293c0 .319.192.694.801.576 4.765-1.589 8.199-6.086 8.199-11.386 0-6.627-5.373-12-12-12z"/>
                  </svg>
                </button>
                <button onClick={() => handleSocialLogin('LinkedIn')} className="w-12 h-12 flex items-center justify-center border-2 border-black rounded-xl hover:bg-gray-100 transition-all duration-200 transform hover:scale-110" aria-label="Register with LinkedIn">
                  <svg className="w-5 h-5" viewBox="0 0 24 24" fill="black">
                    <path d="M20.447 20.452h-3.554v-5.569c0-1.328-.027-3.037-1.852-3.037-1.853 0-2.136 1.445-2.136 2.939v5.667H9.351V9h3.414v1.561h.046c.477-.9 1.637-1.85 3.37-1.85 3.601 0 4.267 2.37 4.267 5.455v6.286zM5.337 7.433c-1.144 0-2.063-.926-2.063-2.065 0-1.138.92-2.063 2.063-2.063 1.14 0 2.064.925 2.064 2.063 0 1.139-.925 2.065-2.064 2.065zm1.782 13.019H3.555V9h3.564v11.452zM22.225 0H1.771C.792 0 0 .774 0 1.729v20.542C0 23.227.792 24 1.771 24h20.451C23.2 24 24 23.227 24 22.271V1.729C24 .774 23.2 0 22.222 0h.003z"/>
                  </svg>
                </button>
              </div>
            </div>
          </div>
        </div>

        {/* Login Form Container - Right Side */}
        <div className={`absolute top-0 right-0 w-full lg:w-1/2 h-full bg-white flex items-center justify-center p-8 lg:p-12 transition-all duration-700 ${isActive ? 'translate-x-full opacity-0 pointer-events-none z-0' : 'translate-x-0 opacity-100 z-20 pointer-events-auto lg:delay-700'}`}>
          <div className="w-full max-w-sm">
            {/* Login Header with Graduation Cap Icon */}
            <div className="flex items-center justify-center gap-3 mb-10">
              <h2 className="text-5xl font-bold text-black">
                Login
              </h2>
              <div className="relative">
                <svg className="w-16 h-16" viewBox="0 0 64 64" fill="none" xmlns="http://www.w3.org/2000/svg">
                  <path d="M32 8L4 20L32 32L60 20L32 8Z" fill="black" stroke="black" strokeWidth="2" strokeLinejoin="round"/>
                  <path d="M12 26V38L32 48L52 38V26" fill="black" stroke="black" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"/>
                  <path d="M56 22V32" stroke="black" strokeWidth="2" strokeLinecap="round"/>
                  <circle cx="56" cy="34" r="2" fill="black"/>
                </svg>
              </div>
            </div>

            {/* Error Message */}
            {loginError && (
              <div className="mb-4 p-3 bg-red-100 border border-red-400 text-red-700 rounded-lg text-sm">
                {loginError}
              </div>
            )}

            {/* Login Form */}
            <form onSubmit={handleLogin} className="space-y-5">
              {/* Email Input */}
              <div className="relative">
                <input
                  type="email"
                  value={loginEmail}
                  onChange={(e) => setLoginEmail(e.target.value)}
                  placeholder="Email"
                  className="w-full px-6 py-3.5 bg-gray-100 rounded-full text-base text-gray-800 placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-gray-300 pr-12 transition-all duration-300"
                  required
                />
                <User className="absolute right-5 top-1/2 -translate-y-1/2 text-black w-5 h-5" />
              </div>

              {/* Password Input */}
              <div className="relative">
                <input
                  type="password"
                  value={loginPassword}
                  onChange={(e) => setLoginPassword(e.target.value)}
                  placeholder="Password"
                  className="w-full px-6 py-3.5 bg-gray-100 rounded-full text-base text-gray-800 placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-gray-300 pr-12 transition-all duration-300"
                  required
                />
                <Lock className="absolute right-5 top-1/2 -translate-y-1/2 text-black w-5 h-5" />
              </div>

              {/* Forgot Password Link */}
              <div className="text-center pt-2">
                <button
                  type="button"
                  onClick={handleForgotPassword}
                  className="text-sm text-gray-700 hover:text-black hover:underline font-medium transition-colors duration-200"
                >
                  Forgot password?
                </button>
              </div>

              {/* Login Button */}
              <div className="flex justify-center pt-2">
                <button
                  type="submit"
                  disabled={loginLoading}
                  className="px-20 py-3.5 bg-black text-white text-lg font-medium rounded-full hover:bg-gray-800 transition-all duration-300 shadow-lg hover:shadow-xl transform hover:scale-105 disabled:opacity-50 disabled:cursor-not-allowed disabled:transform-none"
                >
                  {loginLoading ? 'Logging in...' : 'Login'}
                </button>
              </div>
            </form>

            {/* Social Login Buttons */}
            <div className="mt-8">
              <div className="flex justify-center gap-4">
                <button onClick={() => handleSocialLogin('Google')} className="w-14 h-14 flex items-center justify-center border-2 border-black rounded-xl hover:bg-gray-100 transition-all duration-200 transform hover:scale-110" aria-label="Login with Google">
                  <svg className="w-7 h-7" viewBox="0 0 24 24" fill="black">
                    <path d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z"/>
                    <path d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z"/>
                    <path d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z"/>
                    <path d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z"/>
                  </svg>
                </button>
                <button onClick={() => handleSocialLogin('Facebook')} className="w-14 h-14 flex items-center justify-center border-2 border-black rounded-xl hover:bg-gray-100 transition-all duration-200 transform hover:scale-110" aria-label="Login with Facebook">
                  <svg className="w-6 h-6" viewBox="0 0 24 24" fill="black">
                    <path d="M9.101 23.691v-7.98H6.627v-3.667h2.474v-1.58c0-4.085 1.848-5.978 5.858-5.978.401 0 .955.042 1.468.103a8.68 8.68 0 0 1 1.141.195v3.325a8.623 8.623 0 0 0-.653-.036 26.805 26.805 0 0 0-.733-.009c-.707 0-1.259.096-1.675.309a1.686 1.686 0 0 0-.679.622c-.258.42-.374.995-.374 1.752v1.297h3.919l-.386 3.667h-3.533v7.98H9.101z"/>
                  </svg>
                </button>
                <button onClick={() => handleSocialLogin('GitHub')} className="w-14 h-14 flex items-center justify-center border-2 border-black rounded-xl hover:bg-gray-100 transition-all duration-200 transform hover:scale-110" aria-label="Login with GitHub">
                  <svg className="w-6 h-6" viewBox="0 0 24 24" fill="black">
                    <path d="M12 0c-6.626 0-12 5.373-12 12 0 5.302 3.438 9.8 8.207 11.387.599.111.793-.261.793-.577v-2.234c-3.338.726-4.033-1.416-4.033-1.416-.546-1.387-1.333-1.756-1.333-1.756-1.089-.745.083-.729.083-.729 1.205.084 1.839 1.237 1.839 1.237 1.07 1.834 2.807 1.304 3.492.997.107-.775.418-1.305.762-1.604-2.665-.305-5.467-1.334-5.467-5.931 0-1.311.469-2.381 1.236-3.221-.124-.303-.535-1.524.117-3.176 0 0 1.008-.322 3.301 1.23.957-.266 1.983-.399 3.003-.404 1.02.005 2.047.138 3.006.404 2.291-1.552 3.297-1.23 3.297-1.23.653 1.653.242 2.874.118 3.176.77.84 1.235 1.911 1.235 3.221 0 4.609-2.807 5.624-5.479 5.921.43.372.823 1.102.823 2.222v3.293c0 .319.192.694.801.576 4.765-1.589 8.199-6.086 8.199-11.386 0-6.627-5.373-12-12-12z"/>
                  </svg>
                </button>
                <button onClick={() => handleSocialLogin('LinkedIn')} className="w-14 h-14 flex items-center justify-center border-2 border-black rounded-xl hover:bg-gray-100 transition-all duration-200 transform hover:scale-110" aria-label="Login with LinkedIn">
                  <svg className="w-6 h-6" viewBox="0 0 24 24" fill="black">
                    <path d="M20.447 20.452h-3.554v-5.569c0-1.328-.027-3.037-1.852-3.037-1.853 0-2.136 1.445-2.136 2.939v5.667H9.351V9h3.414v1.561h.046c.477-.9 1.637-1.85 3.37-1.85 3.601 0 4.267 2.37 4.267 5.455v6.286zM5.337 7.433c-1.144 0-2.063-.926-2.063-2.065 0-1.138.92-2.063 2.063-2.063 1.14 0 2.064.925 2.064 2.063 0 1.139-.925 2.065-2.064 2.065zm1.782 13.019H3.555V9h3.564v11.452zM22.225 0H1.771C.792 0 0 .774 0 1.729v20.542C0 23.227.792 24 1.771 24h20.451C23.2 24 24 23.227 24 22.271V1.729C24 .774 23.2 0 22.222 0h.003z"/>
                  </svg>
                </button>
              </div>
            </div>
          </div>
        </div>

        {/* Overlay Panel - Animated Background with Ellipse Shape */}
        <div className={`hidden lg:block absolute top-0 left-1/2 w-1/2 h-full transition-all duration-700 ease-in-out z-10 ${isActive ? 'translate-x-0' : '-translate-x-full'}`}>
            <div className="relative w-full h-full overflow-hidden rounded-3xl">
              {/* Large Ellipse Shape that creates the curved edge effect */}
              <div className="absolute inset-0 bg-black" style={{
                borderRadius: isActive ? '100px 0 0 100px' : '0 100px 100px 0',
                clipPath: isActive 
                  ? 'ellipse(150% 100% at 100% 50%)'
                  : 'ellipse(150% 100% at 0% 50%)',
                transition: 'all 0.7s ease-in-out'
              }}>
              {/* Content for Hello (Login Mode - showing Register prompt) */}
              <div className={`absolute inset-0 flex items-center justify-center text-white p-12 transition-all duration-500 ${isActive ? 'opacity-0 invisible delay-0' : 'opacity-100 visible delay-500'}`}>
                <div className="text-center space-y-8">
                  <div>
                    <p className="text-lg font-light tracking-wide mb-2 text-left">HELLO, WELCOME TO!</p>
                    <h1 className="text-5xl font-bold leading-tight mb-4">Study Assistant</h1>
                  </div>
                  <div>
                    <p className="text-lg mb-6">Don't have an account ?</p>
                    <button
                      onClick={toggleMode}
                      className="px-12 py-3.5 text-lg font-medium italic border-2 border-white rounded-full hover:bg-white hover:text-black transition-all duration-300 transform hover:scale-105"
                    >
                      Register
                    </button>
                  </div>
                </div>
              </div>

              {/* Content for Welcome Back (Register Mode - showing Login prompt) */}
              <div className={`absolute inset-0 flex items-center justify-center text-white p-12 transition-all duration-500 ${isActive ? 'opacity-100 visible delay-500' : 'opacity-0 invisible delay-0'}`}>
                <div className="text-center space-y-8">
                  <div>
                    <p className="text-lg font-light tracking-wide mb-2 ">Study Assistant</p>
                    <h1 className="text-5xl font-bold leading-tight mb-4">Welcome Back!</h1>
                  </div>
                  <div>
                    <p className="text-lg mb-6">Already have an account ?</p>
                    <button
                      onClick={toggleMode}
                      className="px-12 py-3.5 text-lg font-medium italic border-2 border-white rounded-full hover:bg-white hover:text-black transition-all duration-300 transform hover:scale-105"
                    >
                      Login
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* Mobile Toggle Buttons */}
        <div className="lg:hidden absolute bottom-8 left-0 right-0 flex justify-center gap-4 z-40">
          <button
            onClick={() => setIsActive(false)}
            className={`px-8 py-2 rounded-full transition-all duration-300 ${!isActive ? 'bg-black text-white' : 'bg-gray-200 text-black'}`}
          >
            Login
          </button>
          <button
            onClick={() => setIsActive(true)}
            className={`px-8 py-2 rounded-full transition-all duration-300 ${isActive ? 'bg-black text-white' : 'bg-gray-200 text-black'}`}
          >
            Register
          </button>
        </div>
      </div>
    </div>
  );
};

export default LoginPage;

