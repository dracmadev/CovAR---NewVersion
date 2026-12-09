using UnityEngine;
using TMPro; 
using Assets.SimpleLocalization.Scripts; 
using System.Collections.Generic;
using UnityEngine.UI;

public class ProductBlockBehaviour : MonoBehaviour
{
    [Header("PRODUCT BLOCK BEHAVIOUR")]
    [Space()]
    [Header("UI Components")]
    [SerializeField] private TMP_Dropdown _productDropdown;
    [SerializeField] private Image _CurrentProductImage; 
    [SerializeField] private ModelBlockBehaviour _modelBlockUI; 

    [Header("Current Selection data: (Just to see)")]
    [SerializeField] private St_Product[] _IncomingProductList;
    [SerializeField] private St_Product _currentProductSelected;

    private ARObjectManager _ARObjectManager;

    void Start()
    {
        //On CatalogManager
    }

    public void InitProductBlockBehaviour()
    {
        
        GameObject arManagerGO = GameObject.FindGameObjectWithTag("ARObjectManager");
        if (arManagerGO != null)
        {
            _ARObjectManager = arManagerGO.GetComponent<ARObjectManager>();

            if (_ARObjectManager.GetCurrentProductCatalog() == null)
            {
                _ARObjectManager.InitCatalogBehaviour();
            }
        }

        if (_ARObjectManager != null && _ARObjectManager.GetCurrentCompanyData() != null)
        {
            _IncomingProductList = _ARObjectManager.GetCurrentCompanyData()._ProductsArray;

            SetupProductDropdown();
        }
        else
        {
            Debug.LogWarning("No s'ha pogut carregar la llista de productes perquè l'ARObjectManager o la Companyia és null.");
        }
    }

    void SetupProductDropdown()
    {

        if (_productDropdown == null || _IncomingProductList == null || _IncomingProductList.Length == 0) return;

        // Netejem les opcions 
        _productDropdown.ClearOptions();

        // Creem la llista
        List<TMP_Dropdown.OptionData> newOptions = new List<TMP_Dropdown.OptionData>();

        foreach (St_Product product in _IncomingProductList)
        {
            // Traduïm 
            string translatedName = LocalizationManager.Localize(product._ProductKey);
            Sprite productIcon = product._ProductSprite;

            // Creem l'opció buida i assignem 
            TMP_Dropdown.OptionData option = new TMP_Dropdown.OptionData();
            option.text = translatedName;
            option.image = productIcon;

            newOptions.Add(option);
        }

        // Afegim opcions 
        _productDropdown.AddOptions(newOptions);

        _productDropdown.onValueChanged.RemoveListener(OnDropdownProductChanged);
        _productDropdown.onValueChanged.AddListener(OnDropdownProductChanged);

        if (_IncomingProductList.Length > 0)
        {
            _productDropdown.value = 0;
            OnDropdownProductChanged(0);
        }
    }

    public void OnDropdownProductChanged(int index)
    {
        if (_IncomingProductList == null || index >= _IncomingProductList.Length) return;

        _currentProductSelected = _IncomingProductList[index];

        if (_CurrentProductImage != null)
        {
            _CurrentProductImage.sprite = _currentProductSelected._ProductSprite;
        }

        if (_ARObjectManager != null)
        {
            _ARObjectManager.SetCurrentProduct(_currentProductSelected._ProductType);
        }

        if (_modelBlockUI != null && _currentProductSelected._ModelsArray != null)
        {
            St_Model[] modelsArray = _currentProductSelected._ModelsArray;

            St_Model firstModel = null;
            if (modelsArray.Length > 0)
            {
                firstModel = modelsArray[0];
                _ARObjectManager.SetCurrentModel(firstModel._ModelType, firstModel._ModelGeneralType);
            }

            _modelBlockUI.InitCatalogModelBlock(modelsArray, firstModel);
        }
    }

    public void RefreshDropdownLanguageOptions()
    {
        if (_productDropdown == null ||
            _IncomingProductList == null ||
            _IncomingProductList.Length == 0)
        {
            return;
        }

        int selectedIndex = Mathf.Clamp(
            _productDropdown.value, 0, _IncomingProductList.Length - 1);

        var options = new List<TMP_Dropdown.OptionData>(_IncomingProductList.Length);

        foreach (St_Product product in _IncomingProductList)
        {
            options.Add(new TMP_Dropdown.OptionData
            {
                text = LocalizationManager.Localize(product._ProductKey),
                image = product._ProductSprite
            });
        }

        _productDropdown.ClearOptions();
        _productDropdown.AddOptions(options);
        _productDropdown.SetValueWithoutNotify(selectedIndex);
        _productDropdown.RefreshShownValue();
    }
}