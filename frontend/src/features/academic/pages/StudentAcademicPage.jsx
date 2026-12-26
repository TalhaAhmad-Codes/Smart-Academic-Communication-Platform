import AcademicToolsSection from "../components/shared/AcademicToolsSection";
import AcademicHeader from "../components/shared/AcademicHeader";

export default function StudentAcademicPage({ data, role }) {
  return (
    <div className="flex flex-col gap-4 text-primary-text">
      <AcademicHeader role={role} data={data} />
      <AcademicToolsSection data={data} />
    </div>
  );
}
