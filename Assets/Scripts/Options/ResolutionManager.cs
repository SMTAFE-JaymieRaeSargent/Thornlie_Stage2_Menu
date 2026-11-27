using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ResolutionManager : MonoBehaviour
{
    #region Variables
    [SerializeField] TMP_Dropdown _resolutionDropDown;
    List<Resolution> _avaliableResolutions = new List<Resolution>();
    int _currentResolutionIndex = -1;
    #endregion
    #region Properties
    public int CurrentResolution
    {
        get { return _currentResolutionIndex; }
        set { _currentResolutionIndex = value; }
    }
    #endregion
    #region Unity Functions
    private void Start()
    {
        BuildUniqueResolutions();
        _resolutionDropDown.ClearOptions();
        List<string> resolutionOptions = new List<string>();
        for (int i = 0; i < _avaliableResolutions.Count; i++)
        {
            string formattedOption = $"{_avaliableResolutions[i].width} x {_avaliableResolutions[i].height}";
            resolutionOptions.Add(formattedOption);
            if (CurrentResolution == -1)
            {
                if (_avaliableResolutions[i].width == Screen.width && _avaliableResolutions[i].height == Screen.height)
                {
                    CurrentResolution = i;
                }
            }
        }
        if (CurrentResolution == -1)
        {
            CurrentResolution = _avaliableResolutions.Count - 1;
        }
        _resolutionDropDown.AddOptions(resolutionOptions);
        _resolutionDropDown.SetValueWithoutNotify(CurrentResolution);
        _resolutionDropDown.RefreshShownValue();
    }
    #endregion
    #region Private Functions
    private void BuildUniqueResolutions()
    {
        _avaliableResolutions.Clear();
        Resolution[] allResolutions = Screen.resolutions;
        for (int currentAvaliableResolution = 0; currentAvaliableResolution < allResolutions.Length; currentAvaliableResolution++)
        {
            int existingIndex = -1;
            Resolution candidate = allResolutions[currentAvaliableResolution];
            for (int checkMatching = 0; checkMatching < _avaliableResolutions.Count; checkMatching++)
            {
                if (_avaliableResolutions[checkMatching].width == candidate.width && _avaliableResolutions[checkMatching].height == candidate.height)
                {
                    existingIndex = checkMatching;
                    break;
                }
            }
            if (existingIndex == -1)
            {
                _avaliableResolutions.Add(candidate);
            }
            else
            {
                //check the refresh rate
                if (GetRefreshRate(candidate) > GetRefreshRate(_avaliableResolutions[existingIndex]))
                {
                    //different then replace the current version with the new higher refresh rate
                    _avaliableResolutions[existingIndex] = candidate;
                }
            }
        }
    }
    private double GetRefreshRate(Resolution resolution)
    {
        return resolution.refreshRateRatio.value;
    }
    #endregion
    #region Public Functions
    public void SetResolution(int selectedIndex)
    {
        if (selectedIndex < 0 || selectedIndex >= _avaliableResolutions.Count)
        {
            return;
        }
        CurrentResolution = selectedIndex;
        Resolution resolution = _avaliableResolutions[CurrentResolution];
        Screen.SetResolution(resolution.width, resolution.height,Screen.fullScreenMode, resolution.refreshRateRatio);
    }
    #endregion
}
