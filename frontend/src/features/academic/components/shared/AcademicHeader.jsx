import { CalendarDays } from "lucide-react";
import academicHeaderArt from "../../../../assets/academicHeaderArt.svg";

export default function AcademicHeader({ role, data }) {
  if (role === "student") {
    return (
      <header className="flex min-h-24 items-center justify-between gap-4 overflow-hidden rounded-xl bg-linear-to-r from-blue-800 to-blue-600 px-4 py-4 text-white dark:from-slate-800 dark:to-slate-700 sm:min-h-28 sm:px-5">
        <div className="min-w-0">
          <p className="mb-1 text-xs font-semibold uppercase tracking-wider opacity-85">
            Student workspace
          </p>
          <h1 className="m-0 text-xl font-bold sm:text-2xl">
            Academic Data
          </h1>
          <p className="mb-0 mt-1 text-xs opacity-90">
            {data.institution} · {data.program}
          </p>
          <p className="mb-0 mt-1 text-xs opacity-90">
            {data.course} · {data.term}
          </p>
        </div>
        <div className="flex shrink-0 flex-col gap-0.5 rounded-lg border border-white/20 bg-blue-950/25 px-2.5 py-2 dark:border-slate-600 dark:bg-slate-900/60">
          <span className="text-xs font-semibold uppercase tracking-wider opacity-80">
            Current term
          </span>
          <strong className="text-xs font-semibold">{data.semester}</strong>
        </div>
      </header>
    );
  }

  return (
    <header className="relative flex min-h-36 items-center overflow-hidden rounded-xl bg-linear-to-r from-blue-800 to-blue-600 px-5 py-5 text-white dark:from-slate-800 dark:to-slate-700 sm:px-6">
      <div className="relative z-10 max-w-xl">
        <p className="mb-1 text-xs font-semibold uppercase tracking-wider opacity-85">
          {data.workspace}
        </p>
        <h1 className="m-0 text-2xl font-bold sm:text-3xl">
          Academic Data
        </h1>
        <p className="mb-0 mt-1.5 text-xs leading-relaxed opacity-95">
          {data.description}
        </p>
        <p className="mb-0 mt-2 flex items-center gap-1.5 text-xs opacity-90">
          <CalendarDays size={13} aria-hidden="true" />
          {data.term}
        </p>
      </div>
      <img
        src={academicHeaderArt}
        alt=""
        aria-hidden="true"
        className="pointer-events-none absolute right-4 top-1/2 hidden h-auto w-64 -translate-y-1/2 sm:block"
      />
    </header> 
  );
}
