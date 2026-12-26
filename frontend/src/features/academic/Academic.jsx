import { academicByRole } from "./data/academicByRole";
import AdminAcademicPage from "./pages/AdminAcademicPage";
import FacultyAcademicPage from "./pages/FacultyAcademicPage";
import StudentAcademicPage from "./pages/StudentAcademicPage";

const pagesByRole = {
  admin: AdminAcademicPage,
  faculty: FacultyAcademicPage,
  student: StudentAcademicPage,
};

export default function Academic({ role }) {
  const normalizedRole = role?.toLowerCase();
  const Page = pagesByRole[normalizedRole];

  if (!Page) return null;

  return (
    <Page
      data={academicByRole[normalizedRole]}
      role={normalizedRole}
    />
  );
}