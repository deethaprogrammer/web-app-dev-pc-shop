import { Link } from "react-router-dom";
import { inputStyle } from "./CreateAccount";
import { useState, type SubmitEvent } from "react";
import { baseUrl } from "../api/apiClient";
import { useAuth } from "../context/useAuth";
import { type AuthUser } from "../context/authContextType";

export default function Login() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [message, setMessage] = useState("");
  const { login } = useAuth();

  const handleSubmit = async (event: SubmitEvent<HTMLFormElement>) => {
    event.preventDefault();
    setMessage("");

    try {
      const response = await fetch(`${baseUrl}/api/auth/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password }),
      });

      if(!response.ok) {
        throw new Error(`Login failed. Unknown email or wrong passowrd`);
      }

      const user: AuthUser = await response.json();
      login(user);

    } catch (err) {
      setMessage(err instanceof Error ? err.message : "Could not connect to the server.");
    }

  }


    return (
        <div className="mx-auto w-full max-w-md px-6 py-12 flex flex-col gap-8">
            <section className="flex flex-col items-center text-center gap-2">
                <h1 className="text-4xl font-bold">Welcome back</h1>
                <p className="text-olive-800">Log in to see your builds.</p>
            </section>

            <form
              className="rounded-lg outline-1 outline-olive-300 p-6 flex flex-col gap-4"
              onSubmit={handleSubmit}
            >
                <div className="flex flex-col gap-1">
                    <label htmlFor="email" className="font-medium">E-mail address</label>
                    <input
                        id="email"
                        type="email"
                        placeholder="user@example.com"
                        className={inputStyle}
                        onChange={(event) => { setEmail(event.target.value) }}
                        required
                    />
                </div>

                <div className="flex flex-col gap-1">
                    <label htmlFor="password" className="font-medium">Password</label>
                    <input
                        id="password"
                        type="password"
                        maxLength={50}
                        placeholder="Enter your password"
                        className={inputStyle}
                        onChange={(event) => { setPassword(event.target.value) }}
                        required
                    />
                </div>

                <button
                    type="submit"
                    className="mt-2 px-6 py-3 rounded-full bg-olive-600 text-olive-50 font-medium transition-colors hover:bg-olive-700"
                >
                    Log in
                </button>

                {message && (
                    <p className="rounded-lg bg-red-100 px-4 py-3 text-red-700">
                        {message}
                    </p>
                )}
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