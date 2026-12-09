using System;
using System.Collections.Generic;
using Assets.SimpleLocalization.Scripts;
using TMPro;
using UnityEngine;

public class LocalizationController : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _LanguageDropdown;
    
    private WebRequestManager _WebRequestManager;

    private const string LangKey = "Language";
    private const string Spanish = "Spanish";
    private const string French = "French";
    private const string German = "Deutsch";

    private static readonly string[] AllLanguages = { Spanish, French, German };
    private static readonly string[] AstralpoolLanguages = { Spanish, French };
    private static readonly string[] BacLanguages = { Spanish, German };

    private E_CompanyType _currentCompany;
    private string[] _availableLanguages = AllLanguages;

    private void Awake()
    {
        LocalizationManager.Read();
    }

    private void Start()
    {
        if (_WebRequestManager == null)
        {
            GameObject managerObject = GameObject.FindGameObjectWithTag("WebRequestManager");

            if (managerObject != null)
                _WebRequestManager = managerObject.GetComponent<WebRequestManager>();
        }

        string language = PlayerPrefs.GetString(LangKey, GetSystemLanguage());
        RefreshLanguages(GetCompany(), language);

        _LanguageDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    private void LateUpdate()
    {
        E_CompanyType company = GetCompany();

        if (company != _currentCompany)
            RefreshLanguages(company, LocalizationManager.Language);
    }

    private void OnDestroy()
    {
        if (_LanguageDropdown != null)
            _LanguageDropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
    }

    private E_CompanyType GetCompany()
    {
        return _WebRequestManager != null
            ? _WebRequestManager.GetCurrentCompany()
            : E_CompanyType.None;
    }

    private void RefreshLanguages(E_CompanyType company, string language)
    {
        _currentCompany = company;

        switch (company)
        {
            case E_CompanyType.Astralpool:
                _availableLanguages = AstralpoolLanguages;

                if (language == German)
                    language = French;

                break;

            case E_CompanyType.BACPoolSystems:
                _availableLanguages = BacLanguages;

                if (language == French)
                    language = German;

                break;

            default:
                _availableLanguages = AllLanguages;
                break;
        }

        int selectedIndex = Array.IndexOf(_availableLanguages, language);
        if (selectedIndex < 0)
            selectedIndex = 0;

        var labels = new List<string>(_availableLanguages.Length);
        foreach (string languageKey in _availableLanguages)
            labels.Add(GetLanguageLabel(languageKey));

        _LanguageDropdown.ClearOptions();
        _LanguageDropdown.AddOptions(labels);
        _LanguageDropdown.SetValueWithoutNotify(selectedIndex);
        _LanguageDropdown.RefreshShownValue();

        ApplyLanguage(_availableLanguages[selectedIndex]);
    }

    private void OnDropdownValueChanged(int index)
    {
        if (index >= 0 && index < _availableLanguages.Length)
            ApplyLanguage(_availableLanguages[index]);
    }

    private void ApplyLanguage(string language)
    {
        if (LocalizationManager.Language != language)
            LocalizationManager.Language = language;

        if (PlayerPrefs.GetString(LangKey) != language)
        {
            PlayerPrefs.SetString(LangKey, language);
            PlayerPrefs.Save();
        }
    }

    private static string GetSystemLanguage()
    {
        switch (Application.systemLanguage)
        {
            case SystemLanguage.French:
                return French;

            case SystemLanguage.German:
                return German;

            default:
                return Spanish;
        }
    }

    private static string GetLanguageLabel(string language)
    {
        switch (language)
        {
            case French:
                return "Français";

            case German:
                return "Deutsch";

            default:
                return "Español";
        }
    }
}