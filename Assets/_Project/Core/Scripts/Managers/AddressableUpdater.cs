using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AddressableUpdater : MonoBehaviour
{
    void Start()
    {
        // Check for a new catalog version
        Addressables.CheckForCatalogUpdates().Completed += HandleCatalogUpdate;
    }

    private void HandleCatalogUpdate(AsyncOperationHandle<System.Collections.Generic.List<string>> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded && handle.Result.Count > 0)
        {
            // If updates are found, download the new catalog
            Addressables.UpdateCatalogs().Completed += OnCatalogUpdated;
        }

    }

    private void OnCatalogUpdated(AsyncOperationHandle<System.Collections.Generic.List<IResourceLocator>> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("Addressables Updated Successfully!");
            // Now assets will load from the updated bundles
        }
    }

    // private void HandleCatalogUpdate(AsyncOperationHandle<List<string>> handle)
    // {
    //     if (handle.Status == AsyncOperationStatus.Succeeded && handle.Result.Count > 0)
    //     {
    //         // If updates are found, download the new catalog
    //         Addressables.UpdateCatalogs().Completed += OnCatalogUpdated;
    //     }
    // }


}
