import { Link } from "react-router-dom";

export default function About(){
    return(
        <div className="mx-auto w-full max-w-5xl px-6 py-12 flex flex-col gap-12">
            <section className="flex flex-col items-center text-center gap-4">
                <h1 className="text-4xl font-bold">About us</h1>
                <p className="max-w-2xl text-lg text-olive-800">
                    We help you build the perfect PC. Whether you are putting together your
                    first gaming rig or speccing a workstation for work, we make choosing
                    parts simple and transparent.
                </p>
            </section>

            <section className="grid gap-6 sm:grid-cols-3">
                <div className="rounded-lg outline-1 outline-olive-300 p-6 flex flex-col gap-2">
                    <h2 className="text-xl font-semibold">Build with confidence</h2>
                    <p className="text-olive-800">
                        Our compatibility checks warn you about mismatched parts before you
                        spend a single euro.
                    </p>
                </div>
                <div className="rounded-lg outline-1 outline-olive-300 p-6 flex flex-col gap-2">
                    <h2 className="text-xl font-semibold">Community driven</h2>
                    <p className="text-olive-800">
                        Browse builds shared by other members and get inspired by real
                        configurations and prices.
                    </p>
                </div>
                <div className="rounded-lg outline-1 outline-olive-300 p-6 flex flex-col gap-2">
                    <h2 className="text-xl font-semibold">Pre builts too</h2>
                    <p className="text-olive-800">
                        No time to build it yourself? Pick one of our ready-to-go systems,
                        from budget to workstation.
                    </p>
                </div>
            </section>

            <section className="flex flex-col items-center gap-4">
                <h2 className="text-2xl font-semibold">Ready to start?</h2>
                <div className="flex gap-4">
                    <Link
                        to="/create"
                        className="px-6 py-3 rounded-full bg-olive-600 text-olive-50 font-medium transition-colors hover:bg-olive-700"
                    >
                        Start a build
                    </Link>
                    <Link
                        to="/prebuilts"
                        className="px-6 py-3 rounded-full outline-1 outline-olive-600 text-olive-800 font-medium transition-colors hover:bg-olive-100"
                    >
                        Browse pre builts
                    </Link>
                </div>
            </section>
        </div>
    )
}
