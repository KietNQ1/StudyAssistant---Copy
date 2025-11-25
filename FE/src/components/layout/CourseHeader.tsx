import React from "react";

import logo from "../../assets/images/logo.png";
import searchIcon from "../../assets/images/search.png";
import ring from "../../assets/images/ring.png";
import user from "../../assets/images/user.png";

const CourseHeader = () => {
    return (
        <header className="bg-black text-white flex items-center justify-between h-16 px-6 font-sans">

            {/* LEFT — Logo + Menu */}
            <div className="flex items-center gap-10">

                <a href="/" className="flex-shrink-0">
                    <img src={logo} alt="Logo" className="h-12" />
                </a>

                <nav>
                    <ul className="flex items-center gap-8">
                        <li>
                            <a
                                href="#"
                                className="text-xl font-black pb-1 border-b-2 border-white"
                            >
                                Courses
                            </a>
                        </li>

                        <li>
                            <a
                                href="#"
                                className="text-xl font-black text-gray-400 hover:text-white"
                            >
                                My Learn
                            </a>
                        </li>
                    </ul>
                </nav>
            </div>

            {/* CENTER — Search */}
            <div className="flex-1 mx-10">
                <div className="relative max-w-lg mx-auto">
                    <input
                        type="text"
                        placeholder="Search courses..."
                        className="w-full h-10 bg-gray-200 text-black placeholder-gray-500 
                                   rounded-full pl-5 pr-12 focus:outline-none"
                    />

                    <button className="absolute right-0 top-0 h-10 w-10 bg-white rounded-full 
                                       flex items-center justify-center hover:bg-gray-100">
                        <img src={searchIcon} alt="Search" className="h-5 w-5" />
                    </button>
                </div>
            </div>

            {/* RIGHT — Notification + User */}
            <div className="flex items-center gap-6">
                <a href="#" className="hover:opacity-80">
                    <img src={ring} alt="Notifications" className="h-7 w-7" />
                </a>

                <a href="#" className="hover:opacity-80">
                    <img src={user} alt="User" className="h-7 w-7" />
                </a>
            </div>
        </header>
    );
};

export default CourseHeader;
