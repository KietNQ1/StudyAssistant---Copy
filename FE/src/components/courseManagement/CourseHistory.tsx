import React from "react";
import historyIcon from "../../assets/images/genhistory.png";


const CourseHistory = () => {
    return (
        <div className="w-[380px] bg-[#f5f5f5] rounded-xl shadow-md border p-6">
            <div className="flex items-center gap-3 mb-6">
                <img src={historyIcon} className="w-7 h-7" />
                <h2 className="text-xl font-bold">Course History</h2>
            </div>

            <div className="space-y-4">
                <div className="h-[80px] bg-white border rounded-lg shadow-sm"></div>
                <div className="h-[80px] bg-white border rounded-lg shadow-sm"></div>
                <div className="h-[80px] bg-white border rounded-lg shadow-sm"></div>
            </div>

            <button className="w-full mt-6 h-10 rounded-xl border shadow-sm bg-white hover:bg-gray-100">
                View all history
            </button>
        </div>
    );
};

export default CourseHistory;
