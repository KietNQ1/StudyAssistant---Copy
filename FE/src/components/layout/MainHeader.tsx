import React from "react";
import { Link } from "react-router-dom";
import logo from "../../assets/images/logo.png";
import signin from "../../assets/images/signin.png";

const MainHeader = () => {
    return (
        <header className="bg-black text-white h-16 flex items-center px-6">

            {/* LEFT: Logo + Title */}
            <a href="/" className="flex items-center gap-3 ml-[3px]">
                <img
                    src={logo}
                    alt="Study Assistant Logo"
                    className="h-12 w-auto object-contain"
                />
                <span className="text-2xl font-black tracking-tight">
                    Study Assistant
                </span>
            </a>

            {/* CENTER: Menu */}
            <nav className="flex-1 flex items-center justify-center">
                <ul className="flex items-center gap-20">
                    <li>
                        <Link to="#" className="text-sm font-medium hover:text-gray-300">
                            Task List
                        </Link>
                    </li>

                    <li>
                        <Link to="#" className="text-sm font-medium hover:text-gray-300">
                            Study Items
                        </Link>
                    </li>

                    <li>
                        <Link
                            to="/home"
                            className="text-sm font-medium hover:text-gray-300"
                        >
                            Course
                        </Link>
                    </li>

                    <li>
                        <Link to="#" className="text-sm font-medium hover:text-gray-300">
                            Chat
                        </Link>
                    </li>
                </ul>
            </nav>

            {/* RIGHT: Sign in */}
            <Link
                to="/login"
                className="flex items-center gap-2 bg-white text-black px-5 py-2 rounded-full text-sm font-semibold hover:bg-gray-200 transition-colors mr-[3px]"
            >
                <img src={signin} className="h-5 w-5" />
                <span>Sign in</span>
            </Link>

        </header>
    );
};

export default MainHeader;
