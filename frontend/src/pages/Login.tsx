import { Link } from "react-router-dom";
import { inputStyle } from "./CreateAccount";

export default function Login() {
    return (
        <div className="mx-auto w-full max-w-md px-6 py-12 flex flex-col gap-8">
            <section className="flex flex-col items-center text-center gap-2">
                <h1 className="text-4xl font-bold">Welcome back</h1>
                <p className="text-olive-800">Log in to see your builds.</p>
            </section>

            <form className="rounded-lg outline-1 outline-olive-300 p-6 flex flex-col gap-4">
                <div className="flex flex-col gap-1">
                    <label htmlFor="email" className="font-medium">E-mail address</label>
                    <input
                        id="email"
                        type="email"
                        placeholder="user@example.com"
                        className={inputStyle}
                        required
                    />
                </div>

                <div className="flex flex-col gap-1">
                    <label htmlFor="password" className="font-medium">Password</label>
                    <input
                        id="password"
                        type="password"
                        placeholder="Enter your password"
                        className={inputStyle}
                        required
                    />
                </div>

                <button
                    type="submit"
                    className="mt-2 px-6 py-3 rounded-full bg-olive-600 text-olive-50 font-medium transition-colors hover:bg-olive-700"
                >
                    Log in
                </button>
            </form>

            <p className="text-center text-olive-800">
                No account yet?{" "}
                <Link to="/CreateAccount" className="font-semibold underline hover:text-olive-600">
                    Create one
                </Link>
            </p>
        </div>
    );
}