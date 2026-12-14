import {CommunityList} from "../components/community/CommList.tsx";
import { useEffect, useState } from "react";
import type { Build } from "../types/Build.ts";
import {getCommunityBuilds} from "../api/communityBuild.ts";

export default function CommPc(){
  const [builds, setBuilds] = useState<Build[]>([]);

  useEffect(() => {
    getCommunityBuilds()
      .then((data) => setBuilds(data))
      .catch((err) => console.error(err));
  }, []);

    return(
        <>
          <div className=" px-6 py-6 grid grid-cols-[repeat(auto-fill,minmax(220px,1fr))] gap-4">
            <CommunityList
              Comm={builds}
            />
          </div>
        </>
    )
}
