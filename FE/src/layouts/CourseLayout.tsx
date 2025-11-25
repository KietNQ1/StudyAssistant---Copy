import { Outlet, Navigate } from "react-router-dom";
import CourseHeader from "../components/layout/CourseHeader";

export default function CourseLayout() {
  // const token = localStorage.getItem("token");
  // if (!token) return <Navigate to="/" />;

  return (
    <>
      <CourseHeader />
      <Outlet />
    </>
  );
}
