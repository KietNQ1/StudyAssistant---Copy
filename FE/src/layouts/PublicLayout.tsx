import { Outlet } from "react-router-dom";
import MainHeader from "../components/layout/MainHeader";


export default function PublicLayout() {
  return (
    <>
      <MainHeader />
      <Outlet />
    </>
  );
}
