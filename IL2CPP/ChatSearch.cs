using System;
using ChatShared;
using EFT.UI.Chat;
using HarmonyLib;
using UnityEngine;

namespace SearchBarExtended.Patch
{
	[HarmonyPatch(typeof(ChatScreen), nameof(ChatScreen.Show))]
	internal static class ContactSearchPatch
	{
		private static void Postfix(ChatScreen __instance) =>
			PanelSearch.Attach(__instance.UI, new Contacts(__instance));
	}

	internal sealed class Contacts(ChatScreen screen)
		: PanelSearch(screen, Settings.ContactSearch, "搜索会话")
	{
		protected override bool Available => screen._social != null && screen._dialoguesContainer != null;
		protected override void Position()
		{
			var friends = Bounds(screen._friendsButton);
			var plus = Bounds(screen._createGroupDialog);
			float right = plus.xMin - 7;
			float width = Mathf.Min(176, right - friends.xMax - 6);
			Place(right - width, friends.center.y - 12, width, 24);
		}

		protected override void Apply()
		{
			if (screen.isActiveAndEnabled && screen._social != null)
				screen.UpdateDialoguesContainer(screen._selectedDialogsGroup);
		}

		internal static bool Accept(ChatScreen owner, UpdatableChatDialogue dialogue)
		{
			var bar = Find<Contacts>(owner);
			if (bar == null || bar.Query.Length == 0 || dialogue == null) return true;
			try
			{
				return bar.Matches(owner._social.GetDialogueHeaderByType(dialogue)) ||
					bar.Matches(dialogue.Name) || bar.Matches(dialogue.Profile?.LocalizedNickname);
			}
			catch (Exception) { return true; }
		}

		internal static void Paint(DialogueView view)
		{
			var owner = view.GetComponentInParent<ChatScreen>(true);
			if (owner != null) Find<Contacts>(owner)?.Mark(view._playerNameLabel);
		}
	}

	[HarmonyPatch(typeof(ChatScreen), nameof(ChatScreen.FilterDialogue))]
	internal static class ContactFilterPatch
	{
		private static void Postfix(ChatScreen __instance, UpdatableChatDialogue __0, ref bool __result)
		{
			if (__result) __result = Contacts.Accept(__instance, __0);
		}
	}

	[HarmonyPatch(typeof(DialogueView), nameof(DialogueView.Show))]
	internal static class ContactPaintPatch
	{
		private static void Postfix(DialogueView __instance) => Contacts.Paint(__instance);
	}

	[HarmonyPatch(typeof(MessagesContainer), nameof(MessagesContainer.Show))]
	internal static class HistorySearchPatch
	{
		private static void Postfix(MessagesContainer __instance) =>
			PanelSearch.Attach(__instance.UI, new History(__instance));
	}

	internal sealed class History(MessagesContainer container)
		: PanelSearch(container, Settings.HistorySearch, "搜索历史消息")
	{
		private ChatScreen Screen => container._screen;
		protected override RectTransform Parent => Screen.GetComponent<RectTransform>();
		protected override bool Available => Screen != null && container._dialogue != null &&
			RuntimeCompat.SameObject(container._social?.SelectedDialogue, container._dialogue);
		protected override void Position()
		{
			var close = Bounds(Screen._closeButton);
			var pane = Bounds(Screen._messagesContainerParent);
			float width = Mathf.Min(230, pane.width * 0.30f);
			Place(close.xMin - width - 12, close.center.y - 12, width, 24);
		}

		protected override void Apply()
		{
			var projection = container._messageList;
			var source = container._dialogue?.ChatMessages;
			if (projection == null || source == null || !projection._sources.ContainsKey(source)) return;
			// Rebuild only the scroller's projection. Clear() would unsubscribe the
			// projection from incoming messages. Never modify the conversation itself.
			projection.RemoveItems(source);
			projection.AddItems(source, source);
			if (container.isActiveAndEnabled) container.ScrollToTheBottom();
		}

		internal static bool Accept(MessagesContainer owner, DialogueChatMessage message)
		{
			var bar = Find<History>(owner);
			if (bar == null || bar.Query.Length == 0 || message == null) return true;
			try
			{
				if (bar.Matches(message.ParsedText())) return true;
				if (message.Type == EMessageType.SystemMessage && bar.Matches(message.SystemText)) return true;
				return !message.ParseLocalizationForMessage && bar.Matches(message.Text);
			}
			catch (Exception) { return bar.Matches(message.Text); }
		}

		internal static void Paint(MessageView view)
		{
			var owner = view.GetComponentInParent<MessagesContainer>(true);
			if (owner != null) Find<History>(owner)?.Mark(view._senderMessage?._textMessage);
		}
	}

	[HarmonyPatch(typeof(MessagesContainer), nameof(MessagesContainer.MessageDataFromMessage))]
	internal static class HistoryFilterPatch
	{
		private static void Postfix(MessagesContainer __instance, DialogueChatMessage __0, ref bool __result)
		{
			if (__result) __result = History.Accept(__instance, __0);
		}
	}

	[HarmonyPatch(typeof(MessageView), nameof(MessageView.SetSenderMessage))]
	internal static class HistoryPaintPatch
	{
		private static void Postfix(MessageView __instance) => History.Paint(__instance);
	}
}
