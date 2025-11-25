/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      // Bắt đầu phần mở rộng theme
      keyframes: {
        // 1. Định nghĩa keyframes cho animation xoay thuận chiều
        rotate: {
          'from': { transform: 'rotate(0deg)' },
          'to': { transform: 'rotate(360deg)' },
        },
        // 2. Định nghĩa keyframes cho animation xoay ngược chiều
        'counter-rotate': {
          'from': { transform: 'rotate(0deg)' },
          'to': { transform: 'rotate(-360deg)' },
        },
      },
      animation: {
        // 3. Định nghĩa class tiện ích (utility class) tương ứng
        // Đã sửa thời gian từ 15s thành 20s (thời gian xoay của animation trong component React)
        'rotate': 'rotate 20s linear infinite', 
        'counter-rotate': 'counter-rotate 20s linear infinite',
      },
    },
  },
  plugins: [],
}