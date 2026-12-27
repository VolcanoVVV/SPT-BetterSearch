# Compare interop input fields with the reviewed SPT 5.0 inventory.
# This checks coverage of the inventory, not the behavior of a Harmony patch.
param([Parameter(Mandatory)][string]$GamePath)
$ErrorActionPreference = 'Stop'
$localFilters = @(
    'ProfileEditor.UI.SimpleEquipmentItemSelector.inputField'
    'Hideout.ProductionPanel._searchInputField'
    'UI.EquipmentBuildsScreen._searchInputField'
    'UI.MasteringScreen._searchWeaponInputField'
    'UI.TasksFilterInput._inputField'
    'UI.TasksScreen._searchField'
    'UI.BrowseCategoriesPanel.SearchInputField'
    'UI.EquipItemWindow._inputField'
    'UI.StashSearchWindow._searchField'
    'UI.Matchmaker.RaidReadyList._inputField'
    'UI.Builds.MagPresetsListView._searchField'
)
$excluded = @(
    # Editor and server queries
    'ProfileEditor.UI.DressItemPanel.inputField'
    'UI.Chat.ChatFriendsPanel._friendsInputField'
    # Commands, login, names, free text
    'UI.ConsoleScreen._enterCommandField'
    'UI.ConsoleScreen._logsPanel'
    'UI.SetNicknameScreen`2._nicknameInput'
    'UI.EditTagWindow._tagInput'
    'UI.LoginScreen`2._loginInput'
    'UI.LoginScreen`2._passwordInput'
    'UI.MapMarkerWindow._note'
    'UI.EditBuildScreen._buildName'
    'UI.NoteWindow._note'
    'UI.RestorePasswordScreen._login'
    'UI.TextAnswerView._inputField'
    'UI.ValidateDeviceIdScreen`2._deviceIdInputField'
    'UI.Settings.GameSettingsTab._nicknameInput'
    'UI.Chat.ChatCreateDialoguePanel._dialogNameInputField'
    'UI.Chat.ChatScreen._chatInputField'
    'UI.Browser.BrowserUI._addressField'
    'UI.Builds.EditBuildNameWindow._inputField'
    'UI.Builds.MagPresetEditor._presetNameInput'
    # Numeric inputs
    'UI.BarterSchemePanel._quantity'
    'UI.IntSlider._valueInput'
    'UI.NumberSlider._valueInput'
    'UI.StepSlider._valueInput'
    'UI.Ragfair.HandoverExchangeableItemsWindow._inputField'
    'UI.Ragfair.HandoverRagfairMoneyWindow._inputField'
    'UI.Ragfair.RagfairFilterWindow._estimatedPriceFrom'
    'UI.Ragfair.RagfairFilterWindow._estimatedPriceTo'
    'UI.Ragfair.RagfairFilterWindow._quantityFrom'
    'UI.Ragfair.RagfairFilterWindow._quantityTo'
    'UI.Ragfair.RagfairFilterWindow._conditionFrom'
    'UI.Ragfair.RagfairFilterWindow._conditionTo'
    'UI.Ragfair.RequirementView._inputField'
    'UI.Builds.AmmoPresetView._countInputField'
)
Add-Type -Path (Join-Path $GamePath 'BepInEx/core/Mono.Cecil.dll')
$assembly = (Resolve-Path -LiteralPath (Join-Path $GamePath 'BepInEx/interop/Assembly-CSharp.dll')).Path
$module = [Mono.Cecil.ModuleDefinition]::ReadModule($assembly)
try {
    $fields = @(foreach ($type in $module.Types) {
        if ($type.Namespace -notlike 'EFT.*') { continue }
        foreach ($property in $type.Properties) {
            if ($property.PropertyType.Name -match 'InputField') {
                $type.FullName.Substring(4) + '.' + $property.Name
            }
        }
    })
    $changes = Compare-Object -ReferenceObject ($localFilters + $excluded) -DifferenceObject $fields -CaseSensitive
    foreach ($change in $changes) {
        $reason = if ($change.SideIndicator -eq '=>') { 'Unclassified' } else { 'Missing' }
        Write-Warning "$reason EFT.$($change.InputObject)"
    }
    if ($changes) { throw 'Review changed input fields before updating the inventory.' }
    Write-Output "Reviewed $($fields.Count) fields: $($localFilters.Count) local filters, $($excluded.Count) excluded."
} finally {
    $module.Dispose()
}
