import React from "react";

import cat from "../../assets/images/cat.png";
import flc from "../../assets/images/flc.jpg";
import chatai from "../../assets/images/chatai.jpg";
import note from "../../assets/images/note.jpg";
import pdf from "../../assets/images/pdf.jpg";
import quiz from "../../assets/images/quiz.jpg";


// =========================================================
// LOGIC TÍNH TOÁN VỊ TRÍ HÌNH TRÒN VỚI TYPESCRIPT
// =========================================================

interface IconDataItem {
    angle: number;
    name: string;
    image: string;
}

const RADIUS = 140;

const ICON_DATA: IconDataItem[] = [
    { angle: -90, name: 'pdf', image: pdf },
    { angle: -18, name: 'flc', image: flc },
    { angle: 54, name: 'chatai', image: chatai },
    { angle: 126, name: 'note', image: note },
    { angle: 198, name: 'quiz', image: quiz }
];

interface Position {
    x: number;
    y: number;
}

const calculatePosition = (angle: number): Position => {
    const rad = (angle * Math.PI) / 180;
    return {
        x: RADIUS * Math.cos(rad),
        y: RADIUS * Math.sin(rad)
    };
};
// END LOGIC TÍNH TOÁN
// =========================================================


const LandingPage: React.FC = () => {
    return (
        <div className="w-full bg-white font-sans">
            {/* ================== HERO SECTION ================== */}
            <section className="max-w-7xl mx-auto px-8 py-16 grid grid-cols-1 lg:grid-cols-2 gap-10 relative">

                {/* LEFT CONTENT */}
                <div>
                    <button className="px-5 py-2 bg-black text-white rounded-full text-sm font-semibold shadow-md">
                        Get Started Free
                    </button>

                    <h1 className="mt-6 text-4xl md:text-5xl font-bold leading-snug text-black">
                        <span className="italic font-extrabold">Knowledge</span> is not in the
                        <br /> pages of a book but in
                        <br /> how <span className="font-extrabold">you walk</span> with it.
                    </h1>

                    {/* Watch Demo */}
                    <div className="flex items-center gap-4 mt-6">
                        <button className="w-12 h-12 flex items-center justify-center bg-black text-white rounded-full shadow-md">
                            ▶
                        </button>
                        <span className="font-medium">Watch Demo</span>
                    </div>

                    {/* Dots */}
                    <div className="flex gap-2 mt-10">
                        <div className="w-3 h-3 rounded-full bg-gray-300"></div>
                        <div className="w-3 h-3 rounded-full bg-gray-300"></div>
                        <div className="w-3 h-3 rounded-full bg-gray-300"></div>
                        <div className="w-3 h-3 rounded-full bg-gray-300"></div>
                    </div>
                </div>

                {/* RIGHT SIDE ICON CLUSTER (ANIMATED) */}
                <div className="relative w-full h-96 flex items-center justify-center overflow-hidden">
    
                    {/* Decorative Boxes */}
                    <div className="absolute -right-6 top-10 w-72 h-72 border border-gray-300 rounded-xl rotate-[12deg] opacity-20 hidden md:block"></div>
                    <div className="absolute -right-10 top-20 w-72 h-72 border border-gray-300 rounded-xl rotate-[22deg] opacity-15 hidden md:block"></div>

                    {/* Main container trung tâm */}
                    <div className="relative w-80 h-80 flex items-center justify-center">
                        
                        {/* Cat - Center (không xoay) */}
                        <div className="relative z-20 w-40 h-40 flex items-center justify-center">
                            <img
                                src={cat}
                                alt="cat"
                                className="w-full h-full object-contain drop-shadow-xl"
                                loading="lazy"
                            />
                        </div>

                        {/* Rotating container - Áp dụng animation 'animate-rotate' */}
                        <div className="absolute inset-0 flex items-center justify-center animate-rotate">
                            {ICON_DATA.map((pos, index) => {
                                const position = calculatePosition(pos.angle);
                                
                                return (
                                    <div
                                        key={index}
                                        // ĐÃ THAY ĐỔI: Thêm `overflow-hidden` và loại bỏ `flex items-center justify-center`
                                        className="absolute w-16 h-16 bg-white rounded-full shadow-lg overflow-hidden" 
                                        style={{
                                            left: '50%',
                                            top: '50%',
                                            transform: `translate(calc(-50% + ${position.x}px), calc(-50% + ${position.y}px))`
                                        }}
                                    >
                                        {/* ĐÃ THAY ĐỔI: Đặt `w-full h-full object-cover` */}
                                        <img 
                                            src={pos.image} 
                                            className="w-full h-full object-cover animate-counter-rotate" 
                                            alt={pos.name}
                                            loading="lazy"
                                        />
                                    </div>
                                );
                            })}
                        </div>
                    </div>
                </div>
            </section>

            {/* ================== STATS SECTION ================== */}
            <section className="w-full border-t border-gray-200 bg-white">
                <div className="max-w-6xl mx-auto px-8 py-12 grid grid-cols-1 sm:grid-cols-3 gap-8 text-center">

                    <div className="bg-black text-white py-8 rounded-[30px] shadow-xl">
                        <h2 className="text-4xl font-extrabold">10K +</h2>
                        <p className="mt-2 opacity-90">Student</p>
                    </div>

                    <div className="bg-black text-white py-8 rounded-[30px] shadow-xl">
                        <h2 className="text-4xl font-extrabold">500 +</h2>
                        <p className="mt-2 opacity-90">Courses</p>
                    </div>

                    <div className="bg-black text-white py-8 rounded-[30px] shadow-xl">
                        <h2 className="text-4xl font-extrabold">95 %</h2>
                        <p className="mt-2 opacity-90">Success Rate</p>
                    </div>
                </div>
            </section>

            {/* ================== FEATURE HEADER ================== */}
            <section className="text-center py-16 bg-[#f5f5f5]">
                <button className="px-5 py-1 bg-black text-white rounded-full text-sm font-semibold shadow-md mb-4">
                    Feature
                </button>

                <h1 className="text-3xl md:text-4xl font-extrabold text-black">
                    Everything You Need to Succeed
                </h1>

                <p className="text-gray-500 mt-3 max-w-xl mx-auto">
                    Powerful AI-driven tools designed to enhance your learning experience
                </p>
            </section>

            {/* ================== FEATURES SECTION ================== */}
            <section className="bg-white py-16 md:py-24">
                <div className="container mx-auto max-w-6xl px-6">
                    <div className="grid grid-cols-1 md:grid-cols-3 gap-10">

                        <div className="bg-white p-6 rounded-3xl border-4 border-black shadow-[8px_8px_0_#000000] hover:-translate-y-1 transition-transform">
                            <h3 className="font-bold text-lg mb-2">AI Chat Assistant</h3>
                            <p className="text-gray-600 text-sm">
                                Chat with your documents using advanced RAG technology powered by Google Gemini AI.
                            </p>
                        </div>

                        <div className="bg-white p-6 rounded-3xl border-4 border-black shadow-[8px_8px_0_#000000] hover:-translate-y-1 transition-transform">
                            <h3 className="font-bold text-lg mb-2">Auto Quiz Generator</h3>
                            <p className="text-gray-600 text-sm">
                                Generate quizzes automatically from your study materials with instant grading.
                            </p>
                        </div>

                        <div className="bg-white p-6 rounded-3xl border-4 border-black shadow-[8px_8px_0_#000000] hover:-translate-y-1 transition-transform">
                            <h3 className="font-bold text-lg mb-2">Progress Dashboard</h3>
                            <p className="text-gray-600 text-sm">
                                Track your learning journey with detailed analytics and progress insights.
                            </p>
                        </div>

                        <div className="bg-white p-6 rounded-3xl border-4 border-black shadow-[8px_8px_0_#000000] hover:-translate-y-1 transition-transform">
                            <h3 className="font-bold text-lg mb-2">Cloud Storage</h3>
                            <p className="text-gray-600 text-sm">
                                Securely store and access your documents anywhere with Google Cloud Storage.
                            </p>
                        </div>

                        <div className="bg-white p-6 rounded-3xl border-4 border-black shadow-[8px_8px_0_#000000] hover:-translate-y-1 transition-transform">
                            <h3 className="font-bold text-lg mb-2">Smart Search</h3>
                            <p className="text-gray-600 text-sm">
                                Find what you need instantly with vector-based semantic search technology.
                            </p>
                        </div>

                        <div className="bg-white p-6 rounded-3xl border-4 border-black shadow-[8px_8px_0_#000000] hover:-translate-y-1 transition-transform">
                            <h3 className="font-bold text-lg mb-2">Personalized Learning</h3>
                            <p className="text-gray-600 text-sm">
                                Get customized study recommendations based on your learning patterns.
                            </p>
                        </div>

                    </div>
                </div>
            </section>

            {/* ================== HOW IT WORKS ================== */}
            <section className="bg-white pt-16 pb-24">
                <div className="text-center max-w-2xl mx-auto px-6">
                    <span className="bg-black text-white px-4 py-1.5 text-xs font-bold rounded-full">
                        HOW IT WORKS
                    </span>

                    <h2 className="text-4xl md:text-5xl font-extrabold my-4 text-black">
                        Simple Steps to Success
                    </h2>

                    <p className="text-gray-500 text-lg">
                        Get started in minutes and transform your learning experience
                    </p>
                </div>

                <div className="bg-gray-100 mt-20 py-24">
                    <div className="container mx-auto max-w-3xl px-6 space-y-16">

                        {/* STEP 1 */}
                        <div className="flex items-start gap-6 md:gap-12">
                            <div className="flex-shrink-0 w-12 h-12 bg-black text-white rounded-full flex items-center justify-center text-xl font-bold">
                                1
                            </div>
                            <div>
                                <h3 className="text-2xl font-bold mb-2">Upload Your Documents</h3>
                                <p className="text-gray-600">
                                    Simply drag and drop your study materials, PDFs, or notes. Our system supports multiple formats and processes them instantly!
                                </p>
                            </div>
                        </div>

                        {/* STEP 2 */}
                        <div className="flex items-start gap-6 md:gap-12 flex-row-reverse">
                            <div className="flex-shrink-0 w-12 h-12 bg-black text-white rounded-full flex items-center justify-center text-xl font-bold">
                                2
                            </div>
                            <div className="text-right">
                                <h3 className="text-2xl font-bold mb-2">AI Processes & Understands</h3>
                                <p className="text-gray-600">
                                    Advanced AI powered by Google Gemini analyzes your documents, creates embeddings, and understands the context for accurate responses.
                                </p>
                            </div>
                        </div>

                        {/* STEP 3 */}
                        <div className="flex items-start gap-6 md:gap-12">
                            <div className="flex-shrink-0 w-12 h-12 bg-black text-white rounded-full flex items-center justify-center text-xl font-bold">
                                3
                            </div>
                            <div>
                                <h3 className="text-2xl font-bold mb-2">Chat & Generate Quizzes</h3>
                                <p className="text-gray-600">
                                    Ask questions about your documents, get instant answers with citations, and automatically generate quizzes to test your knowledge.
                                </p>
                            </div>
                        </div>

                        {/* STEP 4 */}
                        <div className="flex items-start gap-6 md:gap-12 flex-row-reverse">
                            <div className="flex-shrink-0 w-12 h-12 bg-black text-white rounded-full flex items-center justify-center text-xl font-bold">
                                4
                            </div>
                            <div className="text-right">
                                <h3 className="text-2xl font-bold mb-2">Track Your Progress</h3>
                                <p className="text-gray-600">
                                    Monitor your learning journey with detailed analytics, streak tracking, and personalized insights to stay motivated.
                                </p>
                            </div>
                        </div>

                    </div>
                </div>
            </section>
        </div>
    );
};

export default LandingPage;