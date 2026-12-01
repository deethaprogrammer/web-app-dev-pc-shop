import { useState, type FormEvent } from "react";
import { baseUrl, errorFromResponse } from "../api/apiClient";


export default function Create(){
    const [username, setUsername] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [confirmPassword, setConfirmPassword] = useState("");
    const [message, setMessage] = useState("");

    const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
      event.preventDefault();

      if (password !== confirmPassword) {
        setMessage("Passwords do not match.");
        return;
      }

      try {
        const response = await fetch(`${baseUrl}/api/users`, {
          method: "POST",
          headers: { "Content-type": "application/json" },
          body: JSON.stringify({username, emailAddress: email, password})
        });

        if (!response.ok) {
          throw await errorFromResponse(response);
        }

        setMessage("Account created.")
      } catch (error) {
        setMessage(error instanceof Error ? error.message : "Request failed.");
      }
    };

    return(
        <div className="min-h-screen flex items-center justify-center bg-olive-300 p-4">
            <div className="w-full max-w-md rounded-2xl bg-olive-400 p-10 shadow-sm">
                <h1 className="text-4xl text-center">
                    Create your account
                </h1>

                <form className="flex flex-col gap-2" onSubmit={handleSubmit}>
                    <label className="mt-4">Username</label>
                    <input
                      type="text"
                      className="border-2 border-b-black rounded-sm"
                      placeholder="Enter your username"
                      value={username}
                      onChange={event => setUsername(event.target.value)}
                      required
                    />

                    <label className="">E-mailadress</label>
                    <input
                      type="email"
                      className="border-2 border-b-black rounded-sm"
                      placeholder="user@example.com"
                      value={email}
                      onChange={event => setEmail(event.target.value)}
                      required
                    />

                    <label className="">Password</label>
                    <input
                      type="password"
                      className="border-2 border-b-black rounded-sm"
                      placeholder="Enter your password"
                      value={password}
                      onChange={event => setPassword(event.target.value)}
                      required
                    />

                    <label className="">Confirm password</label>
                    <input
                      type="password"
                      className="border-2 border-b-black rounded-sm"
                      placeholder="Confirm your password"
                      value={confirmPassword}
                      onChange={event => setConfirmPassword(event.target.value)}
                      required
                    />

                    <button type="submit" className="mt-5 rounded-lg bg-olive-700 text-lg font-semibold text-white shadow transition-colors hover:bg-olive-800">
                        Create account
                    </button>
                </form>
                <p className="text-red-400">{message}</p>
            </div>
        </div>
    )
}
