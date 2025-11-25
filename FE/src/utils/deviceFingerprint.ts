/**
 * Generate a simple device fingerprint based on browser characteristics
 * Note: This is a basic implementation. For production, consider using
 * a library like FingerprintJS for more robust fingerprinting.
 */
export const generateDeviceFingerprint = (): string => {
  const canvas = document.createElement('canvas');
  const ctx = canvas.getContext('2d');
  
  const components = [
    navigator.userAgent,
    navigator.language,
    screen.colorDepth,
    screen.width + 'x' + screen.height,
    new Date().getTimezoneOffset(),
    !!window.sessionStorage,
    !!window.localStorage,
  ];

  // Add canvas fingerprint
  if (ctx) {
    ctx.textBaseline = 'top';
    ctx.font = '14px Arial';
    ctx.textBaseline = 'alphabetic';
    ctx.fillStyle = '#f60';
    ctx.fillRect(125, 1, 62, 20);
    ctx.fillStyle = '#069';
    ctx.fillText('Browser Fingerprint', 2, 15);
    ctx.fillStyle = 'rgba(102, 204, 0, 0.7)';
    ctx.fillText('Browser Fingerprint', 4, 17);
    components.push(canvas.toDataURL());
  }

  return hashString(components.join('###'));
};

// Simple hash function
const hashString = (str: string): string => {
  let hash = 0;
  for (let i = 0; i < str.length; i++) {
    const char = str.charCodeAt(i);
    hash = (hash << 5) - hash + char;
    hash = hash & hash; // Convert to 32bit integer
  }
  return Math.abs(hash).toString(36);
};

// Get or create device fingerprint
export const getDeviceFingerprint = (): string => {
  const STORAGE_KEY = 'device_fingerprint';
  
  // Try to get existing fingerprint from localStorage
  let fingerprint = localStorage.getItem(STORAGE_KEY);
  
  if (!fingerprint) {
    fingerprint = generateDeviceFingerprint();
    localStorage.setItem(STORAGE_KEY, fingerprint);
  }
  
  return fingerprint;
};

