import { useState, type SubmitEvent } from "react";
import { Link } from "react-router-dom";
import { baseUrl, errorFromResponse } from "../api/apiClient";

export const inputStyle ="rounded-lg bg-olive-50 px-3 py-2 outline-1 outline-olive-300 focus:outline-2 focus:outline-olive-600";

export default function CreateAccount() {
    const [username, setUsername] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [confirmPassword, setConfirmPassword] = useState("");
    const [message, setMessage] = useState("");
    const [created, setCreated] = useState(false);

    const handleSubmit = async (event: SubmitEvent<HTMLFormElement>) => {
        event.preventDefault();
        setCreated(false);

        if (password !== confirmPassword) {
            setMessage("Passwords do not match.");
            return;
        }

        try {
            const response = await fetch(`${baseUrl}/api/users`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ username, emailAddress: email, password }),
            });

            if (!response.ok) {
                throw await errorFromResponse(response);
            }

            setMessage("");
            setCreated(true);
        } catch (error) {
            setMessage(error instanceof Error ? error.message : "Request failed.");
        }
    };

    return (
        <div className="mx-auto w-full max-w-md px-6 py-12 flex flex-col gap-8">
            <section className="flex flex-col text-center gap-2">
                <h1 className="text-4xl font-bold">Create your account</h1>
                <p className="text-olive-800">Save your builds and share them with the community.</p>
            </section>

            <form
                onSubmit={handleSubmit}
                className="rounded-lg outline-1 outline-olive-300 p-6 flex flex-col gap-4"
            >
                <div className="flex flex-col gap-1">
                    <label htmlFor="username" className="font-medium">Username</label>
                    <input
                        id="username"
                        type="text"
                        placeholder="Enter your username"
                        className={inputStyle}
                        value={username}
                        onChange={(event) => setUsername(event.target.value)}
                        required
                    />
                </div>

                <div className="flex flex-col gap-1">
                    <label htmlFor="email" className="font-medium">E-mail address</label>
                    <input
                        id="email"
                        type="email"
                        placeholder="user@example.com"
                        className={inputStyle}
                        value={email}
                        onChange={(event) => setEmail(event.target.value)}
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
                        value={password}
                        onChange={(event) => setPassword(event.target.value)}
                        required
                    />
                </div>

                <div className="flex flex-col gap-1">
                    <label htmlFor="confirmPassword" className="font-medium">Confirm password</label>
                    <input
                        id="confirmPassword"
                        type="password"
                        placeholder="Confirm your password"
                        className={inputStyle}
                        value={confirmPassword}
                        onChange={(event) => setConfirmPassword(event.target.value)}
                        required
                    />
                </div>

                <button
                    type="submit"
                    className="mt-2 px-6 py-3 rounded-full bg-olive-600 text-olive-50 font-medium transition-colors hover:bg-olive-700"
                >
                    Create account
                </button>

                {created && (
                    <p className="rounded-lg bg-olive-100 px-4 py-3 text-olive-800">
                        Account created!{" "}
                        <Link to="/Login" className="font-semibold underline hover:text-olive-600">
                            Go to the login page
                        </Link>
                    </p>
                )}

                {message && (
                    <p className="rounded-lg bg-red-100 px-4 py-3 text-red-700">
                        {message}
                    </p>
                )}
            </form>

            <p className="text-center text-olive-800">
                Already have an account?{" "}
                <Link to="/Login" className="font-semibold underline hover:text-olive-600">
                    Log in
                </Link>
            </p>
        </div>
    );
}