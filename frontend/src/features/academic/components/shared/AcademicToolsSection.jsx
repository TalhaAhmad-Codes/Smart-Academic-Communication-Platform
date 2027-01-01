import {
  ArrowUpRight,
  BookOpen,
  CalendarCheck,
  CalendarDays,
  ClipboardList,
  Folder,
  GraduationCap,
  Layers3,
  UsersRound,
} from "lucide-react";

const icons = {
  departments: Layers3,
  users: UsersRound,
  courses: BookOpen,
  degrees: GraduationCap,
  resources: Folder,
  events: CalendarDays,
  exams: ClipboardList,
  attendance: CalendarCheck,
};

const iconStyles = {
  blue: "bg-blue-50 text-blue-600 dark:bg-blue-500/15 dark:text-blue-300",
  violet: "bg-violet-50 text-violet-600 dark:bg-violet-500/15 dark:text-violet-300",
  green: "bg-emerald-50 text-emerald-600 dark:bg-emerald-500/15 dark:text-emerald-300",
  amber: "bg-amber-50 text-amber-600 dark:bg-amber-500/15 dark:text-amber-300",
  rose: "bg-rose-50 text-rose-600 dark:bg-rose-500/15 dark:text-rose-300",
};

export default function AcademicToolsSection({ data = {} }) {
  const tools = Array.isArray(data?.tools) ? data.tools : [];

  if (tools.length === 0) {
    return null;
  }

  return (
    <section
      className="flex flex-col gap-2.5"
      aria-labelledby="academic-tools-heading"
    >
      <div className="flex items-center justify-between gap-4">
        <h2
          id="academic-tools-heading"
          className="m-0 text-base font-semibold text-primary-text"
        >
          {data?.toolsHeading || "Academic tools"}
        </h2>
        <span className="text-xs text-secondary-text">
          {tools.length} tools
        </span>
      </div>
      <div className="grid grid-cols-1 gap-2.5 sm:grid-cols-2 lg:grid-cols-3">
        {tools.map((tool) => {
          const Icon = icons[tool.icon] || BookOpen;
          const iconStyle = iconStyles[tool.color] || iconStyles.blue;

          return (
            <article
              key={tool.title}
              className="card relative min-h-20 rounded-xl p-3"
            >
              <div
                className={`flex h-8 w-8 shrink-0 items-center justify-center rounded-lg ${iconStyle}`}
              >
                <Icon size={17} aria-hidden="true" />
              </div>
              <ArrowUpRight
                className="absolute right-3 top-3.5 text-blue-500"
                size={15}
                aria-hidden="true"
              />
              <h3 className="mb-0 mr-5 mt-2 text-xs font-semibold leading-snug text-slate-900 dark:text-slate-100">
                {tool.title}
              </h3>
              <p className="mb-0 mt-0.5 text-xs leading-relaxed text-secondary-text">
                {tool.description}
              </p>
            </article>
          );
        })}
      </div>
      <section
        className="card flex min-h-13 items-center gap-2.5 rounded-xl px-3 py-2"
        aria-label="Academic term details"
      >
        <span
          className={`flex h-8 w-8 shrink-0 items-center justify-center rounded-lg ${iconStyles.green}`}
        >
          <CalendarDays size={16} aria-hidden="true" />
        </span>
        <div className="flex min-w-0 flex-col gap-0.5">
          <strong className="text-xs font-semibold">{data?.term}</strong>
          <span className="text-xs text-secondary-text">
            {data?.termDescription}
          </span>
        </div>
      </section>
    </section>
  );
}
