import { CommunityList } from "../components/community/CommList"
import CommButton from "../components/community/CommunityButton"
import { useEffect, useState } from "react";
import type { Build } from "../types/Build.ts";
import type {Sticker} from "../types/Sticker.ts";
import {getCommunityBuilds} from "../api/communityBuild.ts";
import {getCommunitySticker} from "../api/communitySticker.ts";

export default function Community(){
  const [builds, setBuilds] = useState<Build[]>([]);
  const [sticker, setSticker] = useState<Sticker[]>([])

  useEffect(() => {
    getCommunityBuilds()
      .then((data) => setBuilds(data))
      .catch((err) => console.error(err));
    getCommunitySticker()
      .then((data) => setSticker(data))
      .catch((err) => console.error(err));
  }, []);

    return(
        <>

        <div className=" absolute px-6 py-6 grid w-full max-w-full h-9/10 gap-6 grid-rows-2 ">
            <div className="flex flex-col gap-2 min-h-0">
              <h2 className="text-xl font-bold">Community builds</h2>
              <div className=" relative flex-1 min-h-0 bg-black/10 border-4 gap-4 rounded-lg overflow-x-auto overflow-y-hidden grid-rows-[minmax(0,1fr)] grid grid-flow-col auto-cols-[calc(33.33%-12px)] border-black/10">
                <CommunityList
                    Comm={builds.slice(0,10)}
                  />
                  <CommButton title="See all pc builds" page="/community/pc" />
              </div>
            </div>
            <div className="flex flex-col gap-2 min-h-0">
              <h2 className="text-xl font-bold shrink-0">Community stickers</h2>
              <div className=" relative flex-1 min-h-0 bg-black/10 border-4 gap-4 rounded-lg overflow-x-auto overflow-y-hidden grid-rows-[minmax(0,1fr)] grid grid-flow-col auto-cols-[calc(33.33%-12px)] border-black/10">
                  <CommunityList
                    Comm={sticker.slice(0,10)}
                  />
                  <CommButton title="See all stickers" page="/community/sticker" />
              </div>
            </div>

        </div>
        </>
    )
}