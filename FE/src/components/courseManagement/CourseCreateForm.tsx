import React, { useState } from "react";
import courseApi from "../../api/courseApi";
import catLogo from "../../assets/images/logo.png";

interface CourseCreateFormProps {
    onCreated: () => void;
}

const CourseCreateForm: React.FC<CourseCreateFormProps> = ({ onCreated }) => {
    const [title, setTitle] = useState("");
    const [description, setDescription] = useState("");

    const [message, setMessage] = useState("");
    const [showModal, setShowModal] = useState(false);

    const handleSubmit = async () => {
        try {
            await courseApi.create({
                userId: 1,
                title,
                description
            });

            setMessage("Course created successfully!");
            setShowModal(true);

            setTitle("");
            setDescription("");

            onCreated();  // 🔥 báo cho parent reload CourseHistory
        }
        catch (err) {
            setMessage("Error creating course.");
            setShowModal(true);
        }
    };

const handleCancel = () => {
    console.log("Cancel clicked!");
    // Logic xử lý hủy bỏ của bạn ở đây (ví dụ: đặt lại state)
};

    return (
        <div className="w-[600px] font-sans">
            {/* MODAL */}
            {showModal && (
                <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
                    <div className="bg-white p-6 rounded-xl shadow-lg max-w-sm w-full border">
                        <h3 className="text-xl font-bold mb-3">Notification</h3>
                        <p className="text-gray-600 mb-6">{message}</p>

                        <button
                            onClick={() => setShowModal(false)}
                            className="w-full py-2 bg-gray-800 text-white rounded-lg hover:bg-black transition"
                        >
                            Close
                        </button>
                    </div>
                </div>
            )}

            {/* FORM */}
            <h1 className="text-center text-4xl font-extrabold mb-6 font-serif">
                Design Your Course
            </h1>

            <div className="bg-white rounded-xl shadow-md border p-8">

                <label className="block font-semibold mb-1 text-lg">
                    Course Name
                </label>
                <input
                    type="text"
                    value={title}
                    placeholder="Enter course title..."
                    className="w-full border rounded-md h-10 px-4 mb-6"
                    onChange={(e) => setTitle(e.target.value)}
                />

                <label className="block font-semibold mb-1 text-lg">
                    Description
                </label>
                <textarea
                    rows={7}
                    value={description}
                    placeholder="Detailed description..."
                    className="w-full border rounded-md px-4 py-3 resize-none"
                    onChange={(e) => setDescription(e.target.value)}
                ></textarea>
            </div>

            {/* BUTTONS */}
            <div className="flex justify-center gap-6 mt-6">

            {/* Nút Create New Course */}
            <button
                type="button"
                onClick={handleSubmit} // Thêm hàm xử lý sự kiện
                className="h-14 px-8 rounded-xl bg-black text-white font-bold shadow-2xl flex items-center gap-3 text-lg hover:bg-gray-800 transition duration-150"
            >
                <img
                    src={catLogo}
                    alt="Course Logo"
                    // Kích thước w-10 h-10 và p-1 (padding)
                    className="w-10 h-10 rounded-full p-1"
                />
                Create New Course
            </button>

            {/* Nút Cancel */}
            <button
                type="button"
                onClick={handleCancel} // Thêm hàm xử lý sự kiện
                className="h-14 px-8 rounded-xl bg-white text-black font-bold shadow-md text-lg ring-1 ring-gray-200 hover:bg-gray-50 transition duration-150"
            >
                Cancel
            </button>
        </div>
        </div>
    );
};

export default CourseCreateForm;
