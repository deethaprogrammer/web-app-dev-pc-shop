import { NavLink } from "react-router-dom";

type ButtonProps = {
  title: string;
  page: string;
};

export default function CommButton({ title, page }: ButtonProps) {
  return (
    <NavLink
      to={page}
      className={"inline-flex items-center justify-center px-4 py-2 text-sm font-medium text-center bg-white duration-200"
      }
    >
      {title}
    </NavLink>
  );
}