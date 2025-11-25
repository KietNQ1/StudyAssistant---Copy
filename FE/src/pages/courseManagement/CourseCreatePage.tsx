import React, { useState } from "react";
import CourseCreateForm from "../../components/courseManagement/CourseCreateForm";
import CourseHistory from "../../components/courseManagement/CourseHistory";

const CreateCoursePage = () => {
    const [reload, setReload] = useState(false);

    return (
        <div className="bg-white min-h-screen flex items-center justify-center p-10">
            <div className="flex gap-12 max-w-6xl mx-auto">
                <CourseCreateForm onCreated={() => setReload(!reload)} />
                {/* <CourseHistory reload={reload} /> */}
                <CourseHistory  />
            </div>
        </div>
    );
};

export default CreateCoursePage;
