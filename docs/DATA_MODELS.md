# WAIUA • DATA_MODELS

```
ValAPIObjects.cs L8 public class Urls
ValAPIObjects.cs L10 public string Name { get; init; }
ValAPIObjects.cs L11 public string Filepath { get; init; }
ValAPIObjects.cs L12 public string Url { get; init; }
ValAPIObjects.cs L15 public class VapiVersionResponse
ValAPIObjects.cs L17 [JsonPropertyName("status")] public int Status { get; set; }
ValAPIObjects.cs L19 [JsonPropertyName("data")] public VapiVersion Data { get; set; }
ValAPIObjects.cs L22 public class VapiVersion
ValAPIObjects.cs L24 [JsonPropertyName("manifestId")] public string ManifestId { get; set; }
ValAPIObjects.cs L26 [JsonPropertyName("branch")] public string Branch { get; set; }
ValAPIObjects.cs L28 [JsonPropertyName("version")] public string Version { get; set; }
ValAPIObjects.cs L30 [JsonPropertyName("buildVersion")] public long BuildVersion { get; set; }
ValAPIObjects.cs L33 public string RiotClientVersion { get; set; }
ValAPIObjects.cs L35 [JsonPropertyName("buildDate")] public string BuildDate { get; set; }
ValAPIObjects.cs L38 public class ValApiMapsResponse
ValAPIObjects.cs L40 [JsonPropertyName("status")] public int Status { get; set; }
ValAPIObjects.cs L42 [JsonPropertyName("data")] public VapiMaps[] Data { get; set; }
ValAPIObjects.cs L45 public class VapiMaps
ValAPIObjects.cs L47 [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
ValAPIObjects.cs L49 [JsonPropertyName("displayName")] public string DisplayName { get; set; }
ValAPIObjects.cs L51 [JsonPropertyName("coordinates")] public string Coordinates { get; set; }
ValAPIObjects.cs L53 [JsonPropertyName("displayIcon")] public Uri DisplayIcon { get; set; }
ValAPIObjects.cs L55 [JsonPropertyName("listViewIcon")] public Uri ListViewIcon { get; set; }
ValAPIObjects.cs L57 [JsonPropertyName("splash")] public Uri Splash { get; set; }
ValAPIObjects.cs L59 [JsonPropertyName("assetPath")] public string AssetPath { get; set; }
ValAPIObjects.cs L61 [JsonPropertyName("mapUrl")] public string MapUrl { get; set; }
ValAPIObjects.cs L63 [JsonPropertyName("xMultiplier")] public double XMultiplier { get; set; }
ValAPIObjects.cs L65 [JsonPropertyName("yMultiplier")] public double YMultiplier { get; set; }
ValAPIObjects.cs L67 [JsonPropertyName("xScalarToAdd")] public double XScalarToAdd { get; set; }
ValAPIObjects.cs L69 [JsonPropertyName("yScalarToAdd")] public double YScalarToAdd { get; set; }
ValAPIObjects.cs L71 [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
ValAPIObjects.cs L74 public class ValApiAgentsResponse
ValAPIObjects.cs L76 [JsonPropertyName("status")] public int Status { get; set; }
ValAPIObjects.cs L78 [JsonPropertyName("data")] public ValApiAgents[] Data { get; set; }
ValAPIObjects.cs L81 public class ValApiAgents
ValAPIObjects.cs L83 [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
ValAPIObjects.cs L85 [JsonPropertyName("displayName")] public string DisplayName { get; set; }
ValAPIObjects.cs L87 [JsonPropertyName("description")] public string Description { get; set; }
ValAPIObjects.cs L89 [JsonPropertyName("developerName")] public string DeveloperName { get; set; }
ValAPIObjects.cs L91 [JsonPropertyName("characterTags")] public string[] CharacterTags { get; set; }
ValAPIObjects.cs L93 [JsonPropertyName("displayIcon")] public Uri DisplayIcon { get; set; }
ValAPIObjects.cs L95 [JsonPropertyName("displayIconSmall")] public Uri DisplayIconSmall { get; set; }
ValAPIObjects.cs L97 [JsonPropertyName("bustPortrait")] public Uri BustPortrait { get; set; }
ValAPIObjects.cs L99 [JsonPropertyName("fullPortrait")] public Uri FullPortrait { get; set; }
ValAPIObjects.cs L101 [JsonPropertyName("killfeedPortrait")] public Uri KillfeedPortrait { get; set; }
ValAPIObjects.cs L103 [JsonPropertyName("background")] public Uri Background { get; set; }
ValAPIObjects.cs L105 [JsonPropertyName("assetPath")] public string AssetPath { get; set; }
ValAPIObjects.cs L108 public bool IsFullPortraitRightFacing { get; set; }
ValAPIObjects.cs L111 public bool IsPlayableCharacter { get; set; }
ValAPIObjects.cs L114 public bool IsAvailableForTest { get; set; }
ValAPIObjects.cs L116 [JsonPropertyName("isBaseContent")] public bool IsBaseContent { get; set; }
ValAPIObjects.cs L118 public Dictionary<string, JsonElement>? ExtensionData { get; set; }
ValAPIObjects.cs L121 public class ValApiSkinsResponse
ValAPIObjects.cs L123 [JsonPropertyName("status")] public int Status { get; set; }
ValAPIObjects.cs L125 [JsonPropertyName("data")] public ValApiSkins[] Data { get; set; }
ValAPIObjects.cs L128 public class ValApiCardsResponse
ValAPIObjects.cs L130 [JsonPropertyName("status")] public int Status { get; set; }
ValAPIObjects.cs L132 [JsonPropertyName("data")] public ValApiCards[] Data { get; set; }
ValAPIObjects.cs L135 public class ValApiSkins
ValAPIObjects.cs L137 [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
ValAPIObjects.cs L139 [JsonPropertyName("displayName")] public string DisplayName { get; set; }
ValAPIObjects.cs L141 [JsonPropertyName("displayIcon")] public Uri DisplayIcon { get; set; }
ValAPIObjects.cs L143 [JsonPropertyName("fullRender")] public Uri FullRender { get; set; }
ValAPIObjects.cs L145 [JsonPropertyName("swatch")] public Uri Swatch { get; set; }
ValAPIObjects.cs L147 [JsonPropertyName("streamedVideo")] public Uri StreamedVideo { get; set; }
ValAPIObjects.cs L149 [JsonPropertyName("assetPath")] public string AssetPath { get; set; }
ValAPIObjects.cs L151 public Dictionary<string, JsonElement>? ExtensionData { get; set; }
ValAPIObjects.cs L154 public class ValApiCards
ValAPIObjects.cs L156 [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
ValAPIObjects.cs L158 [JsonPropertyName("displayName")] public string DisplayName { get; set; }
ValAPIObjects.cs L161 public bool IsHiddenIfNotOwned { get; set; }
ValAPIObjects.cs L163 [JsonPropertyName("themeUuid")] public Guid? ThemeUuid { get; set; }
ValAPIObjects.cs L165 [JsonPropertyName("displayIcon")] public Uri DisplayIcon { get; set; }
ValAPIObjects.cs L167 [JsonPropertyName("smallArt")] public Uri SmallArt { get; set; }
ValAPIObjects.cs L169 [JsonPropertyName("wideArt")] public Uri WideArt { get; set; }
ValAPIObjects.cs L171 [JsonPropertyName("largeArt")] public Uri LargeArt { get; set; }
ValAPIObjects.cs L173 [JsonPropertyName("assetPath")] public string AssetPath { get; set; }
ValAPIObjects.cs L176 public class ValApiSpraysResponse
ValAPIObjects.cs L178 [JsonPropertyName("status")] public long Status { get; set; }
ValAPIObjects.cs L180 [JsonPropertyName("data")] public Datum[] Data { get; set; }
ValAPIObjects.cs L183 public class Datum
ValAPIObjects.cs L185 [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
ValAPIObjects.cs L187 [JsonPropertyName("displayName")] public string DisplayName { get; set; }
ValAPIObjects.cs L191 public string? Category { get; set; }
ValAPIObjects.cs L193 [JsonPropertyName("themeUuid")] public Guid? ThemeUuid { get; set; }
ValAPIObjects.cs L195 [JsonPropertyName("displayIcon")] public Uri DisplayIcon { get; set; }
ValAPIObjects.cs L197 [JsonPropertyName("fullIcon")] public Uri FullIcon { get; set; }
ValAPIObjects.cs L200 public Uri FullTransparentIcon { get; set; }
ValAPIObjects.cs L202 [JsonPropertyName("animationPng")] public Uri AnimationPng { get; set; }
ValAPIObjects.cs L204 [JsonPropertyName("animationGif")] public Uri AnimationGif { get; set; }
ValAPIObjects.cs L206 [JsonPropertyName("assetPath")] public string AssetPath { get; set; }
ValAPIObjects.cs L208 [JsonPropertyName("levels")] public Level[] Levels { get; set; }
ValAPIObjects.cs L211 public class Level
ValAPIObjects.cs L213 [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
ValAPIObjects.cs L215 [JsonPropertyName("sprayLevel")] public long SprayLevel { get; set; }
ValAPIObjects.cs L217 [JsonPropertyName("displayName")] public string DisplayName { get; set; }
ValAPIObjects.cs L219 [JsonPropertyName("displayIcon")] public Uri DisplayIcon { get; set; }
ValAPIObjects.cs L221 [JsonPropertyName("assetPath")] public string AssetPath { get; set; }
ValAPIObjects.cs L224 public class ValApiRanksResponse
ValAPIObjects.cs L226 [JsonPropertyName("status")] public int Status { get; set; }
ValAPIObjects.cs L228 [JsonPropertyName("data")] public ValApiRanks[] Data { get; set; }
ValAPIObjects.cs L231 public class ValApiRanks
ValAPIObjects.cs L233 [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
ValAPIObjects.cs L235 [JsonPropertyName("assetObjectName")] public string AssetObjectName { get; set; }
ValAPIObjects.cs L237 [JsonPropertyName("tiers")] public Tier[] Tiers { get; set; }
ValAPIObjects.cs L239 [JsonPropertyName("assetPath")] public string AssetPath { get; set; }
ValAPIObjects.cs L241 public Dictionary<string, JsonElement>? ExtensionData { get; set; }
ValAPIObjects.cs L244 public class Tier
ValAPIObjects.cs L246 [JsonPropertyName("tier")] public int TierTier { get; set; }
ValAPIObjects.cs L248 [JsonPropertyName("tierName")] public string TierName { get; set; }
ValAPIObjects.cs L250 [JsonPropertyName("division")] public string Division { get; set; }
ValAPIObjects.cs L252 [JsonPropertyName("divisionName")] public string DivisionName { get; set; }
ValAPIObjects.cs L254 [JsonPropertyName("smallIcon")] public Uri SmallIcon { get; set; }
ValAPIObjects.cs L256 [JsonPropertyName("largeIcon")] public Uri LargeIcon { get; set; }
ValAPIObjects.cs L259 public Uri RankTriangleDownIcon { get; set; }
ValAPIObjects.cs L262 public Uri RankTriangleUpIcon { get; set; }
ValAPIObjects.cs L264 public Dictionary<string, JsonElement>? ExtensionData { get; set; }
ValAPIObjects.cs L267 public class ValApiGamemodeResponse
ValAPIObjects.cs L269 [JsonPropertyName("status")] public long Status { get; set; }
ValAPIObjects.cs L271 [JsonPropertyName("data")] public ValApiGamemode[] Data { get; set; }
ValAPIObjects.cs L274 public class ValApiGamemode
ValAPIObjects.cs L276 [JsonPropertyName("uuid")] public Guid Uuid { get; set; }
ValAPIObjects.cs L278 [JsonPropertyName("displayName")] public string DisplayName { get; set; }
ValAPIObjects.cs L280 [JsonPropertyName("duration")] public string Duration { get; set; }
ValAPIObjects.cs L283 public bool AllowsMatchTimeouts { get; set; }
ValAPIObjects.cs L286 public bool IsTeamVoiceAllowed { get; set; }
ValAPIObjects.cs L288 [JsonPropertyName("isMinimapHidden")] public bool IsMinimapHidden { get; set; }
ValAPIObjects.cs L290 [JsonPropertyName("orbCount")] public long OrbCount { get; set; }
ValAPIObjects.cs L292 [JsonPropertyName("teamRoles")] public string[] TeamRoles { get; set; }
ValAPIObjects.cs L294 public Dictionary<string, JsonElement>? ExtensionData { get; set; }
ValAPIObjects.cs L296 [JsonPropertyName("displayIcon")] public Uri DisplayIcon { get; set; }
ValAPIObjects.cs L298 [JsonPropertyName("assetPath")] public string AssetPath { get; set; }
RiotAPIObjects.cs L8 public class EntitlementsResponse
RiotAPIObjects.cs L10 [JsonPropertyName("accessToken")] public string AccessToken { get; set; }
RiotAPIObjects.cs L12 [JsonPropertyName("entitlements")] public object[] Entitlements { get; set; }
RiotAPIObjects.cs L14 [JsonPropertyName("issuer")] public Uri Issuer { get; set; }
RiotAPIObjects.cs L16 [JsonPropertyName("subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L18 [JsonPropertyName("token")] public string Token { get; set; }
RiotAPIObjects.cs L21 public class ExternalSessionsResponse
RiotAPIObjects.cs L23 // [JsonExtensionData] public Dictionary<string, ExternalSessions> RandString { get; set; }
RiotAPIObjects.cs L24 [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
RiotAPIObjects.cs L27 public class ExternalSessions
RiotAPIObjects.cs L29 [JsonPropertyName("exitCode")] public int ExitCode { get; set; }
RiotAPIObjects.cs L31 [JsonPropertyName("exitReason")] public object ExitReason { get; set; }
RiotAPIObjects.cs L33 [JsonPropertyName("isInternal")] public bool IsInternal { get; set; }
RiotAPIObjects.cs L36 public LaunchConfiguration LaunchConfiguration { get; set; }
RiotAPIObjects.cs L39 public string PatchlineFullName { get; set; }
RiotAPIObjects.cs L41 [JsonPropertyName("patchlineId")] public string PatchlineId { get; set; }
RiotAPIObjects.cs L43 [JsonPropertyName("phase")] public string Phase { get; set; }
RiotAPIObjects.cs L45 [JsonPropertyName("productId")] public string ProductId { get; set; }
RiotAPIObjects.cs L47 [JsonPropertyName("version")] public string Version { get; set; }
RiotAPIObjects.cs L50 public class LaunchConfiguration
RiotAPIObjects.cs L52 [JsonPropertyName("arguments")] public string[] Arguments { get; set; }
RiotAPIObjects.cs L54 [JsonPropertyName("executable")] public string Executable { get; set; }
RiotAPIObjects.cs L56 [JsonPropertyName("locale")] public string Locale { get; set; }
RiotAPIObjects.cs L58 [JsonPropertyName("voiceLocale")] public object VoiceLocale { get; set; }
RiotAPIObjects.cs L60 [JsonPropertyName("workingDirectory")] public string WorkingDirectory { get; set; }
RiotAPIObjects.cs L63 public class MatchIDResponse
RiotAPIObjects.cs L65 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L67 [JsonPropertyName("MatchID")] public Guid MatchId { get; set; }
RiotAPIObjects.cs L69 [JsonPropertyName("Version")] public long Version { get; set; }
RiotAPIObjects.cs L72 public class LiveMatchResponse
RiotAPIObjects.cs L74 [JsonPropertyName("MatchID")] public Guid MatchId { get; set; }
RiotAPIObjects.cs L76 [JsonPropertyName("Version")] public long Version { get; set; }
RiotAPIObjects.cs L78 [JsonPropertyName("State")] public string State { get; set; }
RiotAPIObjects.cs L80 [JsonPropertyName("MapID")] public string MapId { get; set; }
RiotAPIObjects.cs L82 [JsonPropertyName("ModeID")] public string ModeId { get; set; }
RiotAPIObjects.cs L84 [JsonPropertyName("ProvisioningFlow")] public string ProvisioningFlow { get; set; }
RiotAPIObjects.cs L86 [JsonPropertyName("GamePodID")] public string GamePodId { get; set; }
RiotAPIObjects.cs L88 [JsonPropertyName("AllMUCName")] public string AllMucName { get; set; }
RiotAPIObjects.cs L90 [JsonPropertyName("TeamMUCName")] public string TeamMucName { get; set; }
RiotAPIObjects.cs L92 [JsonPropertyName("TeamVoiceID")] public string TeamVoiceId { get; set; }
RiotAPIObjects.cs L94 [JsonPropertyName("IsReconnectable")] public bool IsReconnectable { get; set; }
RiotAPIObjects.cs L97 public ConnectionDetails ConnectionDetails { get; set; }
RiotAPIObjects.cs L101 public object PostGameDetails { get; set; }
RiotAPIObjects.cs L103 [JsonPropertyName("Players")] public RiotLivePlayer[] Players { get; set; }
RiotAPIObjects.cs L107 public object MatchmakingData { get; set; }
RiotAPIObjects.cs L110 public class PreMatchResponse
RiotAPIObjects.cs L112 [JsonPropertyName("ID")] public Guid Id { get; set; }
RiotAPIObjects.cs L114 [JsonPropertyName("Version")] public long Version { get; set; }
RiotAPIObjects.cs L116 [JsonPropertyName("Teams")] public PreTeam[] Teams { get; set; }
RiotAPIObjects.cs L118 [JsonPropertyName("AllyTeam")] public PreTeam AllyTeam { get; set; }
RiotAPIObjects.cs L120 [JsonPropertyName("EnemyTeam")] public object EnemyTeam { get; set; }
RiotAPIObjects.cs L122 [JsonPropertyName("ObserverSubjects")] public object[] ObserverSubjects { get; set; }
RiotAPIObjects.cs L124 [JsonPropertyName("MatchCoaches")] public object[] MatchCoaches { get; set; }
RiotAPIObjects.cs L126 [JsonPropertyName("EnemyTeamSize")] public long EnemyTeamSize { get; set; }
RiotAPIObjects.cs L129 public long EnemyTeamLockCount { get; set; }
RiotAPIObjects.cs L131 [JsonPropertyName("PregameState")] public string PregameState { get; set; }
RiotAPIObjects.cs L133 [JsonPropertyName("LastUpdated")] public string LastUpdated { get; set; }
RiotAPIObjects.cs L135 [JsonPropertyName("MapID")] public string MapId { get; set; }
RiotAPIObjects.cs L137 [JsonPropertyName("MapSelectPool")] public object[] MapSelectPool { get; set; }
RiotAPIObjects.cs L139 [JsonPropertyName("BannedMapIDs")] public object[] BannedMapIDs { get; set; }
RiotAPIObjects.cs L141 [JsonPropertyName("CastedVotes")] public object CastedVotes { get; set; }
RiotAPIObjects.cs L143 [JsonPropertyName("MapSelectSteps")] public object[] MapSelectSteps { get; set; }
RiotAPIObjects.cs L145 [JsonPropertyName("MapSelectStep")] public long MapSelectStep { get; set; }
RiotAPIObjects.cs L147 [JsonPropertyName("Team1")] public string Team1 { get; set; }
RiotAPIObjects.cs L149 [JsonPropertyName("GamePodID")] public string GamePodId { get; set; }
RiotAPIObjects.cs L151 [JsonPropertyName("Mode")] public string Mode { get; set; }
RiotAPIObjects.cs L153 [JsonPropertyName("VoiceSessionID")] public string VoiceSessionId { get; set; }
RiotAPIObjects.cs L155 [JsonPropertyName("MUCName")] public string MucName { get; set; }
RiotAPIObjects.cs L157 [JsonPropertyName("QueueID")] public string QueueId { get; set; }
RiotAPIObjects.cs L160 public string ProvisioningFlowId { get; set; }
RiotAPIObjects.cs L162 [JsonPropertyName("IsRanked")] public bool IsRanked { get; set; }
RiotAPIObjects.cs L165 public long PhaseTimeRemainingNs { get; set; }
RiotAPIObjects.cs L168 public long StepTimeRemainingNs { get; set; }
RiotAPIObjects.cs L170 [JsonPropertyName("altModesFlagADA")] public bool AltModesFlagAda { get; set; }
RiotAPIObjects.cs L173 public object TournamentMetadata { get; set; }
RiotAPIObjects.cs L176 public class PreTeam
RiotAPIObjects.cs L178 [JsonPropertyName("TeamID")] public string TeamId { get; set; }
RiotAPIObjects.cs L180 [JsonPropertyName("Players")] public RiotPrePlayer[] Players { get; set; }
RiotAPIObjects.cs L183 public class ConnectionDetails
RiotAPIObjects.cs L185 [JsonPropertyName("GameServerHosts")] public string[] GameServerHosts { get; set; }
RiotAPIObjects.cs L187 [JsonPropertyName("GameServerHost")] public string GameServerHost { get; set; }
RiotAPIObjects.cs L189 [JsonPropertyName("GameServerPort")] public int GameServerPort { get; set; }
RiotAPIObjects.cs L192 public long GameServerObfuscatedIp { get; set; }
RiotAPIObjects.cs L194 [JsonPropertyName("GameClientHash")] public long GameClientHash { get; set; }
RiotAPIObjects.cs L196 [JsonPropertyName("PlayerKey")] public string PlayerKey { get; set; }
RiotAPIObjects.cs L199 public class RiotLivePlayer
RiotAPIObjects.cs L201 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L203 [JsonPropertyName("TeamID")] public string TeamId { get; set; }
RiotAPIObjects.cs L205 [JsonPropertyName("CharacterID")] public Guid CharacterId { get; set; }
RiotAPIObjects.cs L207 [JsonPropertyName("PlayerIdentity")] public PlayerIdentity PlayerIdentity { get; set; }
RiotAPIObjects.cs L210 public SeasonalBadgeInfo SeasonalBadgeInfo { get; set; }
RiotAPIObjects.cs L212 [JsonPropertyName("IsCoach")] public bool IsCoach { get; set; }
RiotAPIObjects.cs L215 public class RiotPrePlayer
RiotAPIObjects.cs L217 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L221 public Guid CharacterId { get; set; }
RiotAPIObjects.cs L224 public string CharacterSelectionState { get; set; }
RiotAPIObjects.cs L227 public string PregamePlayerState { get; set; }
RiotAPIObjects.cs L229 [JsonPropertyName("CompetitiveTier")] public long CompetitiveTier { get; set; }
RiotAPIObjects.cs L230 [JsonPropertyName("PlayerIdentity")] public PlayerIdentity PlayerIdentity { get; set; }
RiotAPIObjects.cs L233 public SeasonalBadgeInfo SeasonalBadgeInfo { get; set; }
RiotAPIObjects.cs L235 [JsonPropertyName("IsCaptain")] public bool IsCaptain { get; set; }
RiotAPIObjects.cs L238 public class PlayerIdentity
RiotAPIObjects.cs L240 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L242 [JsonPropertyName("PlayerCardID")] public Guid PlayerCardId { get; set; }
RiotAPIObjects.cs L244 [JsonPropertyName("PlayerTitleID")] public Guid PlayerTitleId { get; set; }
RiotAPIObjects.cs L246 [JsonPropertyName("AccountLevel")] public int AccountLevel { get; set; }
RiotAPIObjects.cs L249 public Guid PreferredLevelBorderId { get; set; }
RiotAPIObjects.cs L251 [JsonPropertyName("Incognito")] public bool Incognito { get; set; }
RiotAPIObjects.cs L253 [JsonPropertyName("HideAccountLevel")] public bool HideAccountLevel { get; set; }
RiotAPIObjects.cs L256 public class SeasonalBadgeInfo
RiotAPIObjects.cs L258 [JsonPropertyName("SeasonID")] public string SeasonId { get; set; }
RiotAPIObjects.cs L260 [JsonPropertyName("NumberOfWins")] public int NumberOfWins { get; set; }
RiotAPIObjects.cs L262 [JsonPropertyName("WinsByTier")] public object WinsByTier { get; set; }
RiotAPIObjects.cs L264 [JsonPropertyName("Rank")] public int Rank { get; set; }
RiotAPIObjects.cs L266 [JsonPropertyName("LeaderboardRank")] public int LeaderboardRank { get; set; }
RiotAPIObjects.cs L269 public class NameServiceResponse
RiotAPIObjects.cs L271 [JsonPropertyName("DisplayName")] public string DisplayName { get; set; }
RiotAPIObjects.cs L273 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L275 [JsonPropertyName("GameName")] public string GameName { get; set; }
RiotAPIObjects.cs L277 [JsonPropertyName("TagLine")] public string TagLine { get; set; }
RiotAPIObjects.cs L280 public class MatchLoadoutsResponse
RiotAPIObjects.cs L282 [JsonPropertyName("Loadouts")] public LoadoutElement[] Loadouts { get; set; }
RiotAPIObjects.cs L285 public class PreMatchLoadoutsResponse
RiotAPIObjects.cs L287 [JsonPropertyName("Loadouts")] public LoadoutLoadout[] Loadouts { get; set; }
RiotAPIObjects.cs L291 public bool LoadoutsValid { get; set; }
RiotAPIObjects.cs L294 public class LoadoutElement
RiotAPIObjects.cs L298 public Guid CharacterId { get; set; }
RiotAPIObjects.cs L300 [JsonPropertyName("Loadout")] public LoadoutLoadout Loadout { get; set; }
RiotAPIObjects.cs L303 public class LoadoutLoadout
RiotAPIObjects.cs L305 [JsonPropertyName("Sprays")] public Sprays Sprays { get; set; }
RiotAPIObjects.cs L307 [JsonPropertyName("Items")] public Dictionary<string, ItemValue> Items { get; set; }
RiotAPIObjects.cs L310 public class ItemValue
RiotAPIObjects.cs L312 [JsonPropertyName("ID")] public Guid Id { get; set; }
RiotAPIObjects.cs L314 [JsonPropertyName("TypeID")] public Guid TypeId { get; set; }
RiotAPIObjects.cs L316 [JsonPropertyName("Sockets")] public Dictionary<string, Socket> Sockets { get; set; }
RiotAPIObjects.cs L319 public class Socket
RiotAPIObjects.cs L321 [JsonPropertyName("ID")] public Guid Id { get; set; }
RiotAPIObjects.cs L323 [JsonPropertyName("Item")] public SocketItem Item { get; set; }
RiotAPIObjects.cs L326 public class SocketItem
RiotAPIObjects.cs L328 [JsonPropertyName("ID")] public Guid Id { get; set; }
RiotAPIObjects.cs L330 [JsonPropertyName("TypeID")] public Guid TypeId { get; set; }
RiotAPIObjects.cs L333 public class Sprays
RiotAPIObjects.cs L335 [JsonPropertyName("SpraySelections")] public SpraySelection[] SpraySelections { get; set; }
RiotAPIObjects.cs L338 public class SpraySelection
RiotAPIObjects.cs L340 [JsonPropertyName("SocketID")] public Guid SocketId { get; set; }
RiotAPIObjects.cs L342 [JsonPropertyName("SprayID")] public Guid SprayId { get; set; }
RiotAPIObjects.cs L344 [JsonPropertyName("LevelID")] public Guid LevelId { get; set; }
RiotAPIObjects.cs L347 public class CompetitiveUpdatesResponse
RiotAPIObjects.cs L349 [JsonPropertyName("Version")] public long Version { get; set; }
RiotAPIObjects.cs L351 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L353 [JsonPropertyName("Matches")] public CompetitiveUpdates[] Matches { get; set; }
RiotAPIObjects.cs L356 public class CompetitiveUpdates
RiotAPIObjects.cs L358 [JsonPropertyName("MatchID")] public Guid MatchId { get; set; }
RiotAPIObjects.cs L360 [JsonPropertyName("MapID")] public string MapId { get; set; }
RiotAPIObjects.cs L364 public string? SeasonId { get; set; }
RiotAPIObjects.cs L366 [JsonPropertyName("MatchStartTime")] public long MatchStartTime { get; set; }
RiotAPIObjects.cs L368 [JsonPropertyName("TierAfterUpdate")] public int TierAfterUpdate { get; set; }
RiotAPIObjects.cs L370 [JsonPropertyName("TierBeforeUpdate")] public int TierBeforeUpdate { get; set; }
RiotAPIObjects.cs L373 public int RankedRatingAfterUpdate { get; set; }
RiotAPIObjects.cs L376 public int RankedRatingBeforeUpdate { get; set; }
RiotAPIObjects.cs L379 public int RankedRatingEarned { get; set; }
RiotAPIObjects.cs L382 public int RankedRatingPerformanceBonus { get; set; }
RiotAPIObjects.cs L385 public string CompetitiveMovement { get; set; }
RiotAPIObjects.cs L387 [JsonPropertyName("AFKPenalty")] public int AfkPenalty { get; set; }
RiotAPIObjects.cs L390 public class MmrResponse
RiotAPIObjects.cs L392 [JsonPropertyName("Version")] public long Version { get; set; }
RiotAPIObjects.cs L394 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L397 public bool NewPlayerExperienceFinished { get; set; }
RiotAPIObjects.cs L399 [JsonPropertyName("QueueSkills")] public QueueSkills QueueSkills { get; set; }
RiotAPIObjects.cs L402 public CompetitiveUpdates LatestCompetitiveUpdate { get; set; }
RiotAPIObjects.cs L405 public bool IsLeaderboardAnonymized { get; set; }
RiotAPIObjects.cs L408 public bool IsActRankBadgeHidden { get; set; }
RiotAPIObjects.cs L411 // public class LatestCompetitiveUpdate
RiotAPIObjects.cs L413 //     [JsonPropertyName("MatchID")] public Guid MatchId { get; set; }
RiotAPIObjects.cs L415 //     [JsonPropertyName("MapID")] public string MapId { get; set; }
RiotAPIObjects.cs L417 //     [JsonPropertyName("SeasonID")] public Guid SeasonId { get; set; }
RiotAPIObjects.cs L419 //     [JsonPropertyName("MatchStartTime")] public long MatchStartTime { get; set; }
RiotAPIObjects.cs L421 //     [JsonPropertyName("TierAfterUpdate")] public int TierAfterUpdate { get; set; }
RiotAPIObjects.cs L423 //     [JsonPropertyName("TierBeforeUpdate")] public int TierBeforeUpdate { get; set; }
RiotAPIObjects.cs L426 //     public int RankedRatingAfterUpdate { get; set; }
RiotAPIObjects.cs L429 //     public int RankedRatingBeforeUpdate { get; set; }
RiotAPIObjects.cs L432 //     public int RankedRatingEarned { get; set; }
RiotAPIObjects.cs L435 //     public int RankedRatingPerformanceBonus { get; set; }
RiotAPIObjects.cs L438 //     public string CompetitiveMovement { get; set; }
RiotAPIObjects.cs L440 //     [JsonPropertyName("AFKPenalty")] public int AfkPenalty { get; set; }
RiotAPIObjects.cs L443 public class QueueSkills
RiotAPIObjects.cs L445 [JsonPropertyName("competitive")] public Competitive Competitive { get; set; }
RiotAPIObjects.cs L447 [JsonPropertyName("custom")] public Custom Custom { get; set; }
RiotAPIObjects.cs L449 [JsonPropertyName("deathmatch")] public Custom Deathmatch { get; set; }
RiotAPIObjects.cs L451 [JsonPropertyName("ggteam")] public Custom Ggteam { get; set; }
RiotAPIObjects.cs L453 [JsonPropertyName("newmap")] public Custom Newmap { get; set; }
RiotAPIObjects.cs L455 [JsonPropertyName("onefa")] public Custom Onefa { get; set; }
RiotAPIObjects.cs L457 [JsonPropertyName("seeding")] public Seeding Seeding { get; set; }
RiotAPIObjects.cs L459 [JsonPropertyName("snowball")] public Custom Snowball { get; set; }
RiotAPIObjects.cs L461 [JsonPropertyName("spikerush")] public Custom Spikerush { get; set; }
RiotAPIObjects.cs L463 [JsonPropertyName("unrated")] public Custom Unrated { get; set; }
RiotAPIObjects.cs L466 public class Competitive
RiotAPIObjects.cs L469 public int TotalGamesNeededForRating { get; set; }
RiotAPIObjects.cs L472 public int TotalGamesNeededForLeaderboard { get; set; }
RiotAPIObjects.cs L475 public int CurrentSeasonGamesNeededForRating { get; set; }
RiotAPIObjects.cs L478 public SeasonalInfoBySeasonId SeasonalInfoBySeasonId { get; set; }
RiotAPIObjects.cs L481 public class SeasonalInfoBySeasonId
RiotAPIObjects.cs L483 [JsonExtensionData] public Dictionary<string, JsonElement> Act { get; set; }
RiotAPIObjects.cs L486 public class ActInfo
RiotAPIObjects.cs L488 [JsonPropertyName("SeasonID")] public string SeasonId { get; set; }
RiotAPIObjects.cs L490 [JsonPropertyName("NumberOfWins")] public int NumberOfWins { get; set; }
RiotAPIObjects.cs L493 public int NumberOfWinsWithPlacements { get; set; }
RiotAPIObjects.cs L495 [JsonPropertyName("NumberOfGames")] public int NumberOfGames { get; set; }
RiotAPIObjects.cs L497 [JsonPropertyName("Rank")] public int Rank { get; set; }
RiotAPIObjects.cs L499 [JsonPropertyName("CapstoneWins")] public int CapstoneWins { get; set; }
RiotAPIObjects.cs L501 [JsonPropertyName("LeaderboardRank")] public int LeaderboardRank { get; set; }
RiotAPIObjects.cs L503 [JsonPropertyName("CompetitiveTier")] public int CompetitiveTier { get; set; }
RiotAPIObjects.cs L505 [JsonPropertyName("RankedRating")] public int RankedRating { get; set; }
RiotAPIObjects.cs L507 [JsonPropertyName("WinsByTier")] public Dictionary<string, int> WinsByTier { get; set; }
RiotAPIObjects.cs L510 public int GamesNeededForRating { get; set; }
RiotAPIObjects.cs L513 public int TotalWinsNeededForRank { get; set; }
RiotAPIObjects.cs L516 public class Custom
RiotAPIObjects.cs L519 public int TotalGamesNeededForRating { get; set; }
RiotAPIObjects.cs L522 public int TotalGamesNeededForLeaderboard { get; set; }
RiotAPIObjects.cs L525 public int CurrentSeasonGamesNeededForRating { get; set; }
RiotAPIObjects.cs L528 public SeasonalInfoBySeasonId SeasonalInfoBySeasonId { get; set; }
RiotAPIObjects.cs L531 public class Seeding
RiotAPIObjects.cs L534 public int TotalGamesNeededForRating { get; set; }
RiotAPIObjects.cs L537 public int TotalGamesNeededForLeaderboard { get; set; }
RiotAPIObjects.cs L540 public int CurrentSeasonGamesNeededForRating { get; set; }
RiotAPIObjects.cs L543 public SeasonalInfoBySeasonId SeasonalInfoBySeasonId { get; set; }
RiotAPIObjects.cs L546 public class LeaderboardsResponse
RiotAPIObjects.cs L548 [JsonPropertyName("Deployment")] public string Deployment { get; set; }
RiotAPIObjects.cs L550 [JsonPropertyName("QueueID")] public string QueueId { get; set; }
RiotAPIObjects.cs L552 [JsonPropertyName("SeasonID")] public Guid SeasonId { get; set; }
RiotAPIObjects.cs L554 [JsonPropertyName("Players")] public object[] Players { get; set; }
RiotAPIObjects.cs L556 [JsonPropertyName("totalPlayers")] public int TotalPlayers { get; set; }
RiotAPIObjects.cs L559 public int ImmortalStartingPage { get; set; }
RiotAPIObjects.cs L562 public int ImmortalStartingIndex { get; set; }
RiotAPIObjects.cs L565 public int TopTierRrThreshold { get; set; }
RiotAPIObjects.cs L567 [JsonPropertyName("tierDetails")] public Dictionary<string, TierDetail> TierDetails { get; set; }
RiotAPIObjects.cs L569 [JsonPropertyName("startIndex")] public int StartIndex { get; set; }
RiotAPIObjects.cs L571 [JsonPropertyName("query")] public string Query { get; set; }
RiotAPIObjects.cs L574 public class TierDetail
RiotAPIObjects.cs L577 public int RankedRatingThreshold { get; set; }
RiotAPIObjects.cs L579 [JsonPropertyName("startingPage")] public int StartingPage { get; set; }
RiotAPIObjects.cs L581 [JsonPropertyName("startingIndex")] public int StartingIndex { get; set; }
RiotAPIObjects.cs L584 public class ContentResponse
RiotAPIObjects.cs L586 [JsonPropertyName("DisabledIDs")] public object[] DisabledIDs { get; set; }
RiotAPIObjects.cs L588 [JsonPropertyName("Seasons")] public Event[] Seasons { get; set; }
RiotAPIObjects.cs L590 [JsonPropertyName("Events")] public Event[] Events { get; set; }
RiotAPIObjects.cs L593 public class Event
RiotAPIObjects.cs L595 [JsonPropertyName("ID")] public Guid Id { get; set; }
RiotAPIObjects.cs L597 [JsonPropertyName("Name")] public string Name { get; set; }
RiotAPIObjects.cs L599 [JsonPropertyName("StartTime")] public string StartTime { get; set; }
RiotAPIObjects.cs L601 [JsonPropertyName("EndTime")] public string EndTime { get; set; }
RiotAPIObjects.cs L603 [JsonPropertyName("IsActive")] public bool IsActive { get; set; }
RiotAPIObjects.cs L605 [JsonPropertyName("DevelopmentOnly")] public bool DevelopmentOnly { get; set; }
RiotAPIObjects.cs L609 public string? Type { get; set; }
RiotAPIObjects.cs L612 public class PresencesResponse
RiotAPIObjects.cs L614 [JsonPropertyName("presences")] public Presence[] Presences { get; set; }
RiotAPIObjects.cs L617 public class Presence
RiotAPIObjects.cs L619 [JsonPropertyName("actor")] public string Actor { get; set; }
RiotAPIObjects.cs L621 [JsonPropertyName("basic")] public string Basic { get; set; }
RiotAPIObjects.cs L623 [JsonPropertyName("details")] public string Details { get; set; }
RiotAPIObjects.cs L625 [JsonPropertyName("game_name")] public string GameName { get; set; }
RiotAPIObjects.cs L627 [JsonPropertyName("game_tag")] public string GameTag { get; set; }
RiotAPIObjects.cs L629 [JsonPropertyName("location")] public string Location { get; set; }
RiotAPIObjects.cs L631 [JsonPropertyName("msg")] public string Msg { get; set; }
RiotAPIObjects.cs L633 [JsonPropertyName("name")] public string Name { get; set; }
RiotAPIObjects.cs L635 [JsonPropertyName("patchline")] public string Patchline { get; set; }
RiotAPIObjects.cs L637 [JsonPropertyName("pid")] public string Pid { get; set; }
RiotAPIObjects.cs L639 [JsonPropertyName("platform")] public string Platform { get; set; }
RiotAPIObjects.cs L641 [JsonPropertyName("private")] public string Private { get; set; }
RiotAPIObjects.cs L643 [JsonPropertyName("privateJwt")] public object PrivateJwt { get; set; }
RiotAPIObjects.cs L645 [JsonPropertyName("product")] public string Product { get; set; }
RiotAPIObjects.cs L647 [JsonPropertyName("puuid")] public Guid Puuid { get; set; }
RiotAPIObjects.cs L649 [JsonPropertyName("region")] public string Region { get; set; }
RiotAPIObjects.cs L651 [JsonPropertyName("resource")] public string Resource { get; set; }
RiotAPIObjects.cs L653 [JsonPropertyName("state")] public string State { get; set; }
RiotAPIObjects.cs L655 [JsonPropertyName("summary")] public string Summary { get; set; }
RiotAPIObjects.cs L659 public long Time { get; set; }
RiotAPIObjects.cs L662 public class PresencesPrivate
RiotAPIObjects.cs L664 [JsonPropertyName("isValid")] public bool IsValid { get; set; }
RiotAPIObjects.cs L666 [JsonPropertyName("sessionLoopState")] public string SessionLoopState { get; set; }
RiotAPIObjects.cs L669 public string PartyOwnerSessionLoopState { get; set; }
RiotAPIObjects.cs L671 [JsonPropertyName("customGameName")] public string CustomGameName { get; set; }
RiotAPIObjects.cs L673 [JsonPropertyName("customGameTeam")] public string CustomGameTeam { get; set; }
RiotAPIObjects.cs L676 public string PartyOwnerMatchMap { get; set; }
RiotAPIObjects.cs L679 public string PartyOwnerMatchCurrentTeam { get; set; }
RiotAPIObjects.cs L682 public int PartyOwnerMatchScoreAllyTeam { get; set; }
RiotAPIObjects.cs L685 public int PartyOwnerMatchScoreEnemyTeam { get; set; }
RiotAPIObjects.cs L688 public string PartyOwnerProvisioningFlow { get; set; }
RiotAPIObjects.cs L690 [JsonPropertyName("provisioningFlow")] public string ProvisioningFlow { get; set; }
RiotAPIObjects.cs L692 [JsonPropertyName("matchMap")] public string MatchMap { get; set; }
RiotAPIObjects.cs L694 [JsonPropertyName("partyId")] public Guid PartyId { get; set; }
RiotAPIObjects.cs L696 [JsonPropertyName("isPartyOwner")] public bool IsPartyOwner { get; set; }
RiotAPIObjects.cs L698 [JsonPropertyName("partyState")] public string PartyState { get; set; }
RiotAPIObjects.cs L701 public string PartyAccessibility { get; set; }
RiotAPIObjects.cs L703 [JsonPropertyName("maxPartySize")] public int MaxPartySize { get; set; }
RiotAPIObjects.cs L705 [JsonPropertyName("queueId")] public string QueueId { get; set; }
RiotAPIObjects.cs L707 [JsonPropertyName("partyLFM")] public bool PartyLfm { get; set; }
RiotAPIObjects.cs L710 public string PartyClientVersion { get; set; }
RiotAPIObjects.cs L712 [JsonPropertyName("partySize")] public int PartySize { get; set; }
RiotAPIObjects.cs L714 [JsonPropertyName("tournamentId")] public string TournamentId { get; set; }
RiotAPIObjects.cs L716 [JsonPropertyName("rosterId")] public string RosterId { get; set; }
RiotAPIObjects.cs L718 [JsonPropertyName("partyVersion")] public long PartyVersion { get; set; }
RiotAPIObjects.cs L720 [JsonPropertyName("queueEntryTime")] public string QueueEntryTime { get; set; }
RiotAPIObjects.cs L722 [JsonPropertyName("playerCardId")] public Guid PlayerCardId { get; set; }
RiotAPIObjects.cs L726 public Guid PlayerTitleId { get; set; }
RiotAPIObjects.cs L729 public string PreferredLevelBorderId { get; set; }
RiotAPIObjects.cs L731 [JsonPropertyName("accountLevel")] public int AccountLevel { get; set; }
RiotAPIObjects.cs L733 [JsonPropertyName("competitiveTier")] public int CompetitiveTier { get; set; }
RiotAPIObjects.cs L736 public int LeaderboardPosition { get; set; }
RiotAPIObjects.cs L738 [JsonPropertyName("isIdle")] public bool IsIdle { get; set; }
RiotAPIObjects.cs L741 public class PartyIdResponse
RiotAPIObjects.cs L743 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L745 [JsonPropertyName("Version")] public long Version { get; set; }
RiotAPIObjects.cs L747 [JsonPropertyName("CurrentPartyID")] public Guid CurrentPartyId { get; set; }
RiotAPIObjects.cs L749 [JsonPropertyName("Invites")] public object Invites { get; set; }
RiotAPIObjects.cs L751 [JsonPropertyName("Requests")] public object[] Requests { get; set; }
RiotAPIObjects.cs L753 [JsonPropertyName("PlatformInfo")] public PlatformInfo PlatformInfo { get; set; }
RiotAPIObjects.cs L756 public class PlatformInfo
RiotAPIObjects.cs L758 [JsonPropertyName("platformType")] public string PlatformType { get; set; }
RiotAPIObjects.cs L760 [JsonPropertyName("platformOS")] public string PlatformOs { get; set; }
RiotAPIObjects.cs L763 public string PlatformOsVersion { get; set; }
RiotAPIObjects.cs L765 [JsonPropertyName("platformChipset")] public string PlatformChipset { get; set; }
RiotAPIObjects.cs L768 public class PartyResponse
RiotAPIObjects.cs L770 [JsonPropertyName("ID")] public Guid Id { get; set; }
RiotAPIObjects.cs L772 [JsonPropertyName("MUCName")] public string MucName { get; set; }
RiotAPIObjects.cs L774 [JsonPropertyName("VoiceRoomID")] public string VoiceRoomId { get; set; }
RiotAPIObjects.cs L776 [JsonPropertyName("Version")] public long Version { get; set; }
RiotAPIObjects.cs L778 [JsonPropertyName("ClientVersion")] public string ClientVersion { get; set; }
RiotAPIObjects.cs L780 [JsonPropertyName("Members")] public Member[] Members { get; set; }
RiotAPIObjects.cs L782 [JsonPropertyName("State")] public string State { get; set; }
RiotAPIObjects.cs L784 [JsonPropertyName("PreviousState")] public string PreviousState { get; set; }
RiotAPIObjects.cs L787 public string StateTransitionReason { get; set; }
RiotAPIObjects.cs L789 [JsonPropertyName("Accessibility")] public string Accessibility { get; set; }
RiotAPIObjects.cs L791 [JsonPropertyName("CustomGameData")] public CustomGameData CustomGameData { get; set; }
RiotAPIObjects.cs L793 [JsonPropertyName("MatchmakingData")] public MatchmakingData MatchmakingData { get; set; }
RiotAPIObjects.cs L795 [JsonPropertyName("Invites")] public object Invites { get; set; }
RiotAPIObjects.cs L797 [JsonPropertyName("Requests")] public object[] Requests { get; set; }
RiotAPIObjects.cs L799 [JsonPropertyName("QueueEntryTime")] public string QueueEntryTime { get; set; }
RiotAPIObjects.cs L802 public ErrorNotification ErrorNotification { get; set; }
RiotAPIObjects.cs L805 public long RestrictedSeconds { get; set; }
RiotAPIObjects.cs L807 [JsonPropertyName("EligibleQueues")] public string[] EligibleQueues { get; set; }
RiotAPIObjects.cs L810 public object[] QueueIneligibilities { get; set; }
RiotAPIObjects.cs L812 [JsonPropertyName("CheatData")] public CheatData CheatData { get; set; }
RiotAPIObjects.cs L814 [JsonPropertyName("XPBonuses")] public object[] XpBonuses { get; set; }
RiotAPIObjects.cs L817 public class CheatData
RiotAPIObjects.cs L819 [JsonPropertyName("GamePodOverride")] public string GamePodOverride { get; set; }
RiotAPIObjects.cs L822 public bool ForcePostGameProcessing { get; set; }
RiotAPIObjects.cs L825 public class CustomGameData
RiotAPIObjects.cs L827 [JsonPropertyName("Settings")] public Settings Settings { get; set; }
RiotAPIObjects.cs L829 [JsonPropertyName("Membership")] public Membership Membership { get; set; }
RiotAPIObjects.cs L831 [JsonPropertyName("MaxPartySize")] public long MaxPartySize { get; set; }
RiotAPIObjects.cs L834 public bool AutobalanceEnabled { get; set; }
RiotAPIObjects.cs L837 public long AutobalanceMinPlayers { get; set; }
RiotAPIObjects.cs L840 public class Membership
RiotAPIObjects.cs L842 [JsonPropertyName("teamOne")] public TeamOne[] TeamOne { get; set; }
RiotAPIObjects.cs L844 [JsonPropertyName("teamTwo")] public object[] TeamTwo { get; set; }
RiotAPIObjects.cs L846 [JsonPropertyName("teamSpectate")] public object[] TeamSpectate { get; set; }
RiotAPIObjects.cs L848 [JsonPropertyName("teamOneCoaches")] public object[] TeamOneCoaches { get; set; }
RiotAPIObjects.cs L850 [JsonPropertyName("teamTwoCoaches")] public object[] TeamTwoCoaches { get; set; }
RiotAPIObjects.cs L853 public class TeamOne
RiotAPIObjects.cs L855 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L858 public class Settings
RiotAPIObjects.cs L860 [JsonPropertyName("Map")] public string Map { get; set; }
RiotAPIObjects.cs L862 [JsonPropertyName("Mode")] public string Mode { get; set; }
RiotAPIObjects.cs L864 [JsonPropertyName("UseBots")] public bool UseBots { get; set; }
RiotAPIObjects.cs L866 [JsonPropertyName("GamePod")] public string GamePod { get; set; }
RiotAPIObjects.cs L868 [JsonPropertyName("GameRules")] public GameRules GameRules { get; set; }
RiotAPIObjects.cs L871 public class GameRules
RiotAPIObjects.cs L874 public string AllowGameModifiers { get; set; }
RiotAPIObjects.cs L877 public class ErrorNotification
RiotAPIObjects.cs L879 [JsonPropertyName("ErrorType")] public string ErrorType { get; set; }
RiotAPIObjects.cs L881 [JsonPropertyName("ErroredPlayers")] public object ErroredPlayers { get; set; }
RiotAPIObjects.cs L884 public class MatchmakingData
RiotAPIObjects.cs L886 [JsonPropertyName("QueueID")] public string QueueId { get; set; }
RiotAPIObjects.cs L889 public string[] PreferredGamePods { get; set; }
RiotAPIObjects.cs L892 public long SkillDisparityRrPenalty { get; set; }
RiotAPIObjects.cs L895 public class Member
RiotAPIObjects.cs L897 [JsonPropertyName("Subject")] public Guid Subject { get; set; }
RiotAPIObjects.cs L899 [JsonPropertyName("CompetitiveTier")] public long CompetitiveTier { get; set; }
RiotAPIObjects.cs L901 [JsonPropertyName("PlayerIdentity")] public PlayerIdentity PlayerIdentity { get; set; }
RiotAPIObjects.cs L904 public object SeasonalBadgeInfo { get; set; }
RiotAPIObjects.cs L906 [JsonPropertyName("IsOwner")] public bool IsOwner { get; set; }
RiotAPIObjects.cs L909 public long QueueEligibleRemainingAccountLevels { get; set; }
RiotAPIObjects.cs L911 [JsonPropertyName("Pings")] public Ping[] Pings { get; set; }
RiotAPIObjects.cs L913 [JsonPropertyName("IsReady")] public bool IsReady { get; set; }
RiotAPIObjects.cs L915 [JsonPropertyName("IsModerator")] public bool IsModerator { get; set; }
RiotAPIObjects.cs L917 [JsonPropertyName("UseBroadcastHUD")] public bool UseBroadcastHud { get; set; }
RiotAPIObjects.cs L919 [JsonPropertyName("PlatformType")] public string PlatformType { get; set; }
RiotAPIObjects.cs L922 public class Ping
RiotAPIObjects.cs L924 [JsonPropertyName("Ping")] public long PingPing { get; set; }
RiotAPIObjects.cs L926 [JsonPropertyName("GamePodID")] public string GamePodId { get; set; }
CustomObjects.cs L8 public partial class IgnData
CustomObjects.cs L10 [ObservableProperty] private Visibility _trackerDisabled;
CustomObjects.cs L11 [ObservableProperty] private Visibility _trackerEnabled;
CustomObjects.cs L12 [ObservableProperty] private Uri _trackerUri;
CustomObjects.cs L13 [ObservableProperty] private string _username;
CustomObjects.cs L17 public partial class IdentityData
CustomObjects.cs L19 [ObservableProperty] private Uri _image;
CustomObjects.cs L20 [ObservableProperty] private string _name;
CustomObjects.cs L24 public partial class PlayerUIData
CustomObjects.cs L26 [ObservableProperty] private string _backgroundColour;
CustomObjects.cs L27 [ObservableProperty] private string _partyColour;
CustomObjects.cs L28 [ObservableProperty] private Guid _partyUuid;
CustomObjects.cs L29 [ObservableProperty] private Guid _Puuid;
CustomObjects.cs L33 public partial class SeasonData
CustomObjects.cs L35 [ObservableProperty] private Guid _currentSeason;
CustomObjects.cs L36 [ObservableProperty] private Guid _previouspreviouspreviousSeason;
CustomObjects.cs L37 [ObservableProperty] private Guid _previouspreviousSeason;
CustomObjects.cs L38 [ObservableProperty] private Guid _previousSeason;
CustomObjects.cs L42 public partial class SkinData
CustomObjects.cs L44 [ObservableProperty] private Uri _aresImage;
CustomObjects.cs L45 [ObservableProperty] private string _aresName;
CustomObjects.cs L46 [ObservableProperty] private Uri _buckyImage;
CustomObjects.cs L47 [ObservableProperty] private string _buckyName;
CustomObjects.cs L48 [ObservableProperty] private Uri _bulldogImage;
CustomObjects.cs L49 [ObservableProperty] private string _bulldogName;
CustomObjects.cs L50 [ObservableProperty] private Uri _cardImage;
CustomObjects.cs L51 [ObservableProperty] private string _cardName;
CustomObjects.cs L52 [ObservableProperty] private Uri _classicImage;
CustomObjects.cs L53 [ObservableProperty] private string _classicName;
CustomObjects.cs L54 [ObservableProperty] private Uri _frenzyImage;
CustomObjects.cs L55 [ObservableProperty] private string _frenzyName;
CustomObjects.cs L56 [ObservableProperty] private Uri _ghostImage;
CustomObjects.cs L57 [ObservableProperty] private string _ghostName;
CustomObjects.cs L58 [ObservableProperty] private Uri _guardianImage;
CustomObjects.cs L59 [ObservableProperty] private string _guardianName;
CustomObjects.cs L60 [ObservableProperty] private Uri _judgeImage;
CustomObjects.cs L61 [ObservableProperty] private string _judgeName;
CustomObjects.cs L62 [ObservableProperty] private Uri _largeCardImage;
CustomObjects.cs L63 [ObservableProperty] private Uri _marshalImage;
CustomObjects.cs L64 [ObservableProperty] private string _marshalName;
CustomObjects.cs L65 [ObservableProperty] private Uri _meleeImage;
CustomObjects.cs L66 [ObservableProperty] private string _meleeName;
CustomObjects.cs L67 [ObservableProperty] private Uri _odinImage;
CustomObjects.cs L68 [ObservableProperty] private string _odinName;
CustomObjects.cs L69 [ObservableProperty] private Uri _operatorImage;
CustomObjects.cs L70 [ObservableProperty] private string _operatorName;
CustomObjects.cs L71 [ObservableProperty] private Uri _phantomImage;
CustomObjects.cs L72 [ObservableProperty] private string _phantomName;
CustomObjects.cs L73 [ObservableProperty] private Uri _sheriffImage;
CustomObjects.cs L74 [ObservableProperty] private string _sheriffName;
CustomObjects.cs L75 [ObservableProperty] private Uri _shortyImage;
CustomObjects.cs L76 [ObservableProperty] private string _shortyName;
CustomObjects.cs L77 [ObservableProperty] private Uri _spectreImage;
CustomObjects.cs L78 [ObservableProperty] private string _spectreName;
CustomObjects.cs L79 [ObservableProperty] private Uri _spray1Image;
CustomObjects.cs L80 [ObservableProperty] private string _spray1Name;
CustomObjects.cs L81 [ObservableProperty] private Uri _spray2Image;
CustomObjects.cs L82 [ObservableProperty] private string _spray2Name;
CustomObjects.cs L83 [ObservableProperty] private Uri _spray3Image;
CustomObjects.cs L84 [ObservableProperty] private string _spray3Name;
CustomObjects.cs L85 [ObservableProperty] private Uri _stingerImage;
CustomObjects.cs L86 [ObservableProperty] private string _stingerName;
CustomObjects.cs L87 [ObservableProperty] private Uri _vandalImage;
CustomObjects.cs L88 [ObservableProperty] private string _vandalName;
CustomObjects.cs L92 public partial class RankData
CustomObjects.cs L94 [ObservableProperty] private int _maxRr = 100;
CustomObjects.cs L95 [ObservableProperty] private Uri _previouspreviouspreviousrankImage;
CustomObjects.cs L96 [ObservableProperty] private string _previouspreviouspreviousrankName;
CustomObjects.cs L97 [ObservableProperty] private Uri _previouspreviousrankImage;
CustomObjects.cs L98 [ObservableProperty] private string _previouspreviousrankName;
CustomObjects.cs L99 [ObservableProperty] private Uri _previousrankImage;
CustomObjects.cs L100 [ObservableProperty] private string _previousrankName;
CustomObjects.cs L101 [ObservableProperty] private Uri _rankImage;
CustomObjects.cs L102 [ObservableProperty] private string _rankName;
CustomObjects.cs L106 public partial class MatchHistoryData
CustomObjects.cs L108 [ObservableProperty] private int _previousGame;
CustomObjects.cs L109 [ObservableProperty] private string _previousGameColour;
CustomObjects.cs L110 [ObservableProperty] private int _previouspreviousGame;
CustomObjects.cs L111 [ObservableProperty] private string _previouspreviousGameColour;
CustomObjects.cs L112 [ObservableProperty] private int _previouspreviouspreviousGame;
CustomObjects.cs L113 [ObservableProperty] private string _previouspreviouspreviousGameColour;
CustomObjects.cs L114 [ObservableProperty] private int _rankProgress;
CustomObjects.cs L117 public class ValMap
CustomObjects.cs L119 public string Name { get; set; }
CustomObjects.cs L120 public Guid UUID { get; set; }
CustomObjects.cs L123 public class ValCard
CustomObjects.cs L125 public string Name { get; set; }
CustomObjects.cs L126 public Uri Image { get; set; }
CustomObjects.cs L127 public Uri FullImage { get; set; }
CustomObjects.cs L130 public class ValNameImage
CustomObjects.cs L132 public string Name { get; set; }
CustomObjects.cs L133 public Uri Image { get; set; }
CustomObjects.cs L137 public partial class MatchDetails
CustomObjects.cs L139 [ObservableProperty] private string _gameMode;
CustomObjects.cs L140 [ObservableProperty] private Uri _gameModeImage;
CustomObjects.cs L141 [ObservableProperty] private string _map;
CustomObjects.cs L142 [ObservableProperty] private Uri _mapImage;
CustomObjects.cs L143 [ObservableProperty] private string _server;
CustomObjects.cs L147 public partial class Player
CustomObjects.cs L149 [ObservableProperty] private string _accountLevel;
CustomObjects.cs L150 [ObservableProperty] private Visibility _active = Visibility.Collapsed;
CustomObjects.cs L151 [ObservableProperty] private IdentityData _identityData;
CustomObjects.cs L152 [ObservableProperty] private IgnData _ignData;
CustomObjects.cs L153 [ObservableProperty] private MatchHistoryData _matchHistoryData;
CustomObjects.cs L154 [ObservableProperty] private PlayerUIData _playerUiData;
CustomObjects.cs L155 [ObservableProperty] private RankData _rankData;
CustomObjects.cs L156 [ObservableProperty] private SkinData _skinData;
CustomObjects.cs L157 [ObservableProperty] private string _teamId;
CustomObjects.cs L161 public partial class LoadingOverlay
CustomObjects.cs L163 [ObservableProperty] private string _content;
CustomObjects.cs L164 [ObservableProperty] private string _header;
CustomObjects.cs L165 [ObservableProperty] private bool _isBusy;
CustomObjects.cs L166 [ObservableProperty] private int _progress;
```
