import {CommunityList} from "../components/community/CommList.tsx";
import { useEffect, useState } from "react";
import type {Sticker} from "../types/Sticker.ts";
import {getCommunitySticker} from "../api/communitySticker.ts";

export default function CommPc(){
  const [sticker, setSticker] = useState<Sticker[]>([]);

  useEffect(() => {
    getCommunitySticker()
      .then((data) => setSticker(data))
      .catch((err) => console.error(err));
  }, []);

  return(
    <>
      <div className=" px-6 py-6 grid grid-cols-[repeat(auto-fill,minmax(220px,1fr))] gap-4">
        <CommunityList
          Comm={sticker}
        />
      </div>
    </>
  )
}
