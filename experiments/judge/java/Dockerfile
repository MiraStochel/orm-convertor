# The judge of the Java targets Hibernate, EclipseLink and MyBatis.
#
# Every dependency is resolved and the judge is built here, at image build. A run starts the
# JVM alone: no Maven, no network. The image keeps the JDK, because the judge compiles the Java
# files of a reply in-process.
#
#   /opt/judge/target/classes   the judge
#   /opt/judge/lib              its runtime class path: the three frameworks and the JDBC driver
#   /opt/judge/lib-<target>     the class path a reply of that target is compiled against
FROM maven:3.9.11-eclipse-temurin-25-noble

WORKDIR /opt/judge

# The dependencies first, in a layer of their own: it is rebuilt only when a pom changes.
COPY pom.xml ./
COPY libs ./libs
RUN mvn -B -q dependency:copy-dependencies -DoutputDirectory=/opt/judge/lib -DincludeScope=runtime \
 && for target in hibernate eclipselink mybatis; do \
        mvn -B -q -f "libs/$target/pom.xml" dependency:copy-dependencies "-DoutputDirectory=/opt/judge/lib-$target" || exit 1; \
    done \
 && ls /opt/judge/lib/*.jar /opt/judge/lib-hibernate/*.jar /opt/judge/lib-eclipselink/*.jar /opt/judge/lib-mybatis/*.jar > /dev/null

COPY src ./src
RUN mvn -B -q package \
 && test -f /opt/judge/target/classes/experiments/judge/Main.class \
 && chmod -R a+rX /opt/judge

ENV EXPERIMENTS_JUDGE_HOME=/opt/judge

ENTRYPOINT ["java", "-Xmx1g", "-XX:+ExitOnOutOfMemoryError", "-cp", "/opt/judge/target/classes:/opt/judge/lib/*", "experiments.judge.Main"]
CMD []
