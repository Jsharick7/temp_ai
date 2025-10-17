using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity;
using UnityEngine.ProBuilder.MeshOperations;

public class PickupDisplay : MonoBehaviour
{
    private List<PickupBanner> banners = new List<PickupBanner>();
    public int shownBanners;
    private Vector3[] bannerPositions = new Vector3[4];
    [SerializeField] List<Sprite> itemIcons = new List<Sprite>();
    //private Dictionary<string, Texture2D> ;

    void Start()
    {
        bannerPositions[0] = new Vector3(100, 0, 1);
        bannerPositions[1] = new Vector3(25, -75, .8f);
        bannerPositions[2] = new Vector3(-50, -150, .8f);
        bannerPositions[3] = new Vector3(-125, -225, .8f);
        foreach (PickupBanner banner in transform.GetComponentsInChildren<PickupBanner>())
        {
            banners.Add(banner);
            banner.SetPickupDisplay(this);
        }
    }

    public void PickUpCollected(CollectibleType item, int pickupQTY)
    {
        //if shown banners = 0, pick banner 0
        if(shownBanners == 0)
        {
            SetFirstAndUpdate(banners[0], item, pickupQTY);
            shownBanners = 1;
        }
        //else move everything down one, THEN update banner to first position.
        else if (GetExistingBanner(item))
        {
            PickupBanner existingBanner = GetExistingBanner(item);
            int pulledLinePosition = existingBanner.CurrentPosition();

            IncrementBanners(0, pulledLinePosition);
            SetFirstAndUpdate(existingBanner, item, pickupQTY);

        }
        //if it hasn't been collected,take all banners that are on and increment them.
        //pick the next banner that isn't on and put it in pos1
        else if (NextAvailableBanner())
        {
            PickupBanner nextBanner = NextAvailableBanner();
            if (shownBanners <= 3) { shownBanners++; }
            IncrementBanners(0, shownBanners);

            SetFirstAndUpdate(nextBanner, item, pickupQTY);
        }
    }

    void SetFirstAndUpdate(PickupBanner banner, CollectibleType item, int pickupQTY)
    {
        banner.UpdatePosition(0, bannerPositions[0], true);
        banner.UpdateContents(item, pickupQTY);
    }

    PickupBanner GetExistingBanner(CollectibleType item) 
    {
        foreach(PickupBanner banner in banners)
        {
            if (banner.currentItemType() == item && banner.isActive())
            {
                return banner;
            }
        }
        return null;
    }
    PickupBanner NextAvailableBanner()
    {
        foreach (PickupBanner banner in banners)
        {
            if(!banner.isActive())
            {
                return banner;
            }
            else
            {
                if(banner.CurrentPosition() == 3)
                {
                    return banner;
                }
            }
            
        }
        return null;
    }

    void IncrementBanners(int startPos, int endPos)
    {
        foreach (PickupBanner banner in banners)
        {
            if (banner.isActive())
            {
                if (banner.CurrentPosition() >= startPos && banner.CurrentPosition() < endPos)
                {
                    //Debug.Log("Shown Banners: " + shownBanners + " Currect Pos: " + banner.CurrentPosition());
                    int nextPos = banner.CurrentPosition() + 1;
                    if (!(nextPos >= 4))
                    {
                        banner.UpdatePosition(nextPos, bannerPositions[nextPos], false);
                    }
                }
            }
        }
    }

    public Sprite GetItemIcon (int index)
    {
        return itemIcons[index];
    }
}