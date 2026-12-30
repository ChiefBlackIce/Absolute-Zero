local P = {}
AI_CHI = P

-- Tech weights
--   1.0 = 100% the total needs to equal 1.0
function P.TechWeights(voTechnologyData)
	local laTechWeights = {
		0.5, -- landBasedWeight
		0.5, -- landDoctrinesWeight
		0.0, -- airBasedWeight
		0.0, -- airDoctrinesWeight
		0.0, -- navalBasedWeight
		0.0, -- navalDoctrinesWeight
		0.0, -- industrialWeight
		0.0, -- secretWeaponsWeight
		0.0}; -- otherWeight

	return laTechWeights
end
-- END OF TECH RESEARCH OVERIDES

-- Production Overides the main LUA with country specific ones

-- Production Weights
--   1.0 = 100% the total needs to equal 1.0
function P.ProductionWeights(voProductionData)
	local laArray
	local liYear = CCurrentGameState.GetCurrentDate():GetYear()
	
	
	if liYear >= 1943 then
		laArray = {
			0.85, -- Land
			0.15, -- Air
			0.0, -- Sea
			0.0}; -- Other
	elseif liYear >= 1938 then
		laArray  = {
			0.9, -- Land
			0.05, -- Air
			0.0, -- Sea
			0.05}; -- Other
	else
		laArray = {
			0.35, -- Land
			0.15, -- Air
			0.0, -- Sea
			0.50}; -- Other	
	end
	return laArray
end

-- Land ratio distribution
function P.LandRatio(voProductionData)
	local laArray
	local japTag = CCountryDataBase.GetTag("JAP")
	
	if (voProductionData.humanTag == japTag) then
			laArray = {
		infantry_brigade = 8,
		garrison_brigade = 0,
		cavalry_brigade = 0,
		militia_brigade = 0};
	else	
	
	
		laArray = {
		infantry_brigade = 8,
		garrison_brigade = 0,
		cavalry_brigade = 0,
		militia_brigade = 0};
	end
	return laArray
end

-- Air ratio distribution
function P.AirRatio(voProductionData)
	local laArray = {
		interceptor = 1
	};

	return laArray
end

-- Transport to Land unit distribution
-- UNUSED
function P.TransportLandRatio(voProductionData)
	local laArray = {
		0, -- Land
		0,  -- transport
		0}  -- invasion craft
  
	return laArray
end

-- Convoy Ratio control
--- NOTE: If goverment is in Exile these parms are ignored
function P.ConvoyRatio(voProductionData)
	local laArray = {
		0, -- Percentage extra (adds to 100 percent so if you put 10 it will make it 110% of needed amount)
		5, -- If Percentage extra is less than this it will force it up to the amount entered
		10, -- If Percentage extra is greater than this it will force it down to this
		0} -- Escort to Convoy Ratio (Number indicates how many convoys needed to build 1 escort)

	return laArray
end



-- END OF PRODUTION OVERIDES

function P.DiploScore_InviteToFaction(voDiploScoreObj)
	-- Dont join any faction even if allies. Not meant to still exist during historical joining after Pearl Harbor
	return 0
end

function P.DiploScore_GiveMilitaryAccess(viScore, voAI, voCountry)
	local lsCountry = tostring(voCountry)

	-- Do not let Japan in our territory
	if lsCountry == "JAP" then
		viScore = 0
	end

	return viScore
end

function P.ForeignMinister_Alignment(...)
	local usaTag = CCountryDataBase.GetTag("USA")
	local lousaCountry = usaTag:GetCountry()

	-- Make sure Germany is at war and has a border with us
	if lousaCountry:IsAtWar() then
		return Support.AlignmentPush("allies", ...)
	else
		return Support.AlignmentNeutral(...)
	end
end

-- Provinces picked for industrial complexes
function P.Build_Industry(ic, voProductionData)
	
	if (voProductionData.Year <= 1945) then
		ic = Support.Build_Industry(ic, voProductionData, 9415, 20) -- Hongyuan
		ic = Support.Build_Industry(ic, voProductionData, 9478, 20) -- Chongqing
		ic = Support.Build_Industry(ic, voProductionData, 7523, 20) -- Changde
		ic = Support.Build_Industry(ic, voProductionData, 7520, 20) -- Changsha
		ic = Support.Build_Industry(ic, voProductionData, 14254, 20) -- Wuhan Industrial District
		ic = Support.Build_Industry(ic, voProductionData, 7508, 20) -- Wuhan
		ic = Support.Build_Industry(ic, voProductionData, 5681, 20) -- Nanchang
		ic = Support.Build_Industry(ic, voProductionData, 5494, 20) -- Nanjing
		
		return ic, true
	end
	
	return ic, false
end

return AI_CHI