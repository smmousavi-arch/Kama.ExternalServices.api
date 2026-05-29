FROM docker.kamadev.ir/dotnet/aspnet:9.0
#RUN apt-get update && apt-get install -y libfreetype6 libfreetype6-dev fontconfig 
#RUN apt-get install -y imagemagick libmagickcore-6.q16-6-extra
WORKDIR /App

COPY out . 
#COPY  /App/wwwroot/fonts/* /App/
ENV FONTCONFIG_PATH=/tmp

EXPOSE 80

ENTRYPOINT ["dotnet", "Kama.ExternalService.Api.dll"]

