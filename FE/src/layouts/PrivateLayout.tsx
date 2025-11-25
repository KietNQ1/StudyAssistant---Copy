import { Outlet, Navigate } from "react-router-dom";
import MainHeader from "../components/layout/MainHeader";

export default function PrivateLayout() {
  // const token = localStorage.getItem("token");
  // if (!token) return <Navigate to="/" />;

  return (
    <>
      <MainHeader />
      <Outlet />
    </>
  );
}
