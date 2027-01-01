import AcademicHeader from "../components/shared/AcademicHeader";
import AcademicToolsSection from "../components/shared/AcademicToolsSection";

export default function FacultyAcademicPage({ data, role }) {
  return (
    <div className="flex flex-col gap-4 text-primary-text">
      <AcademicHeader role={role} data={data} />
      <AcademicToolsSection data={data} />
    </div>
  );
}
