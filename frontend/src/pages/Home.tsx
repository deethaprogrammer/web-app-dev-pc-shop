import { useAuth } from "../context/useAuth"

export default function Home(){
    const { user } = useAuth();

    return(
        <>
            <h1>Home</h1>
            {user &&
              <h1>Welcome, {user.username}</h1>
            }
        </>
    )
}
