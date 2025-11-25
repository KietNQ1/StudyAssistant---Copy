import React from "react";
import { Link } from 'react-router-dom';
// ====== IMPORT IMAGES ======
import catLogo from "../../assets/images/logo.png";
import catGlass from "../../assets/images/cat.png";
import getStartedBook from "../../assets/images/getstarted.png";
import designCourse from "../../assets/images/designcourse.png";
import createCourse from "../../assets/images/createcourse.png";
import quizIcon from "../../assets/images/quiz.png";
import aiChatIcon from "../../assets/images/logo.png";
import todoIcon from "../../assets/images/todolist.png";
import summaryImg from "../../assets/images/summary.png";
import lessonIcon from "../../assets/images/lesson.png";
import timeIcon from "../../assets/images/time.png";
import computerImg from "../../assets/images/computer.png";


const HomePage = () => {
    return (
        <div className="w-full bg-gray-50 font-sans">
            {/* ================== AI DESIGN HERO BOX ================== */}
            <section className="container mx-auto max-w-4xl px-4 py-12">

                <div className="bg-[#f3f3f3] rounded-lg p-10 shadow-lg relative">

                    <div className="bg-black text-white px-12 py-3 rounded-full absolute -top-6 left-1/2 transform -translate-x-1/2 shadow-xl flex items-center gap-4 text-center">
                        <h2 className="text-lg md:text-xl font-extrabold">
                            LET AI DESIGN YOUR LEARNING PATH
                        </h2>
                        <img src={catGlass} className="h-10 w-10" />
                    </div>


                    <div className="flex items-center mt-6">
                        <p className="text-gray-900 text-base font-medium pr-10 flex-grow">
                            Upload your documents or links — let AI craft a personalized learning roadmap just for you.
                        </p>

                        <a href="/createcourseai" className="flex flex-col items-center group">
                            <img
                                src={getStartedBook}
                                className="h-20 w-20 group-hover:scale-105 transition duration-200"
                            />
                        </a>
                    </div>
                </div>


                {/* ================== CREATE YOUR OWN COURSE ================== */}
                <div className="bg-white border border-gray-200 rounded-lg p-8 shadow-md mt-16 text-center">
                    <h3 className="text-xl font-bold flex flex-col items-center">
                        <img src={designCourse} className="h-10 w-10 mb-2" />
                        Prefer to Create It Yourself
                    </h3>

                    <p className="text-gray-600 text-sm mt-2">
                        Already have a plan? Skip AI and build your course with your own structure, content, and quizzes.
                    </p>

                    <Link
                        to="/courses/create"
                        className="bg-black text-white font-semibold px-6 py-2 rounded-md text-sm mt-4 hover:bg-gray-800 flex items-center justify-center gap-2 mx-auto"
                    >
                        <img src={createCourse} className="h-4 w-4" />
                        Create Your Own Course
                    </Link>


                </div>
            </section>


            {/* ================== DISCOVER SECTION ================== */}
            <section className="bg-[#e5e5e5] py-16">
                <div className="container mx-auto max-w-5xl px-4">

                    <h2 className="text-3xl font-extrabold text-center mb-10">Discover What Else You Can Do</h2>

                    <div className="grid grid-cols-1 md:grid-cols-3 gap-6">

                        <div className="bg-black text-white p-4 rounded-lg shadow-xl flex items-start gap-4">
                            <img src={quizIcon} className="h-8 w-8" />
                            <div>
                                <p className="font-bold text-lg">QUIZ! Auto Quiz Maker</p>
                                <p className="text-xs text-gray-400">
                                    Convert your notes or documents into smart quizzes in seconds.
                                </p>
                            </div>
                        </div>

                        <div className="bg-black text-white p-4 rounded-lg shadow-xl flex items-start gap-4">
                            <img src={aiChatIcon} className="h-8 w-8" />
                            <div>
                                <p className="font-bold text-lg">AI Document Chat</p>
                                <p className="text-xs text-gray-400">
                                    Ask questions about your documents — AI answers based on your uploaded content.
                                </p>
                            </div>
                        </div>

                        <div className="bg-black text-white p-4 rounded-lg shadow-xl flex items-start gap-4">
                            <img src={todoIcon} className="h-8 w-8" />
                            <div>
                                <p className="font-bold text-lg">To-Do List</p>
                                <p className="text-xs text-gray-400">
                                    Create tasks, set goals, and track your learning progress.
                                </p>
                            </div>
                        </div>

                    </div>
                </div>
            </section>


            {/* ================== RECENT COURSES ================== */}
            <section className="container mx-auto max-w-5xl px-4 py-16">
                <h2 className="text-3xl font-extrabold text-center">Your Recent Courses</h2>
                <p className="text-center text-gray-600 mt-2 mb-10">
                    Pick up right where you left off, or start creating new learning content.
                </p>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-8">

                    {/* Card 1 */}
                    <div className="bg-white border border-gray-200 rounded-lg shadow-md p-4 flex">
                        <div className="w-2/5 flex justify-center items-center pr-4">
                            <img src={summaryImg} className="max-w-[120px]" />
                        </div>

                        <div className="w-3/5">
                            <p className="font-bold text-base">Summary: Data Analysis</p>

                            <div className="flex items-center text-sm mt-2 text-gray-900 gap-4">
                                <span className="flex items-center gap-1">
                                    <img src={lessonIcon} className="h-4 w-4" /> 8 Lesson
                                </span>
                                <span className="flex items-center gap-1">
                                    <img src={timeIcon} className="h-4 w-4" /> 1 day ago
                                </span>
                            </div>

                            <div className="mt-3 w-full bg-gray-200 rounded-full h-2">
                                <div className="bg-yellow-400 h-2 rounded-full" style={{ width: "75%" }}></div>
                            </div>

                            <p className="text-xs text-gray-500 mt-1">75% Hoàn thành</p>
                        </div>
                    </div>

                    {/* Card 2 */}
                    <div className="bg-white border border-gray-200 rounded-lg shadow-md p-4 flex">
                        <div className="w-2/5 flex justify-center items-center pr-4">
                            <img src={computerImg} className="max-w-[120px]" />
                        </div>

                        <div className="w-3/5">
                            <p className="font-bold text-base">Information Technology</p>

                            <div className="flex items-center text-sm mt-2 text-gray-900 gap-4">
                                <span className="flex items-center gap-1">
                                    <img src={lessonIcon} className="h-4 w-4" /> 8 Lesson
                                </span>
                                <span className="flex items-center gap-1">
                                    <img src={timeIcon} className="h-4 w-4" /> 5 hours ago
                                </span>
                            </div>

                            <div className="mt-3 w-full bg-gray-200 rounded-full h-2">
                                <div className="bg-yellow-400 h-2 rounded-full" style={{ width: "50%" }}></div>
                            </div>

                            <p className="text-xs text-gray-500 mt-1">50% Hoàn thành</p>
                        </div>
                    </div>

                </div>
            </section>

        </div>
    );
};

export default HomePage;
