<template>
  <div v-if="!loading">
    <div class="header">
        <img alt="Q logo" src="../icons/Q_Icon.png" class="logo" />
        <div class="font-monospace pt-2"> QuaverEd, Inc. </div>
    </div>
    <div class="top-repositories mt-4 mb-5" v-if="!viewDetailsOpen">
      <h2>Top 100 Highest Starred GitHub Repositories</h2>
      <div class="top-repository-table list-group">
        <div class="d-flex justify-content-between p-2 mx-2">
          <span>Repository Title</span>
          <span>View Details</span>
        </div>
        <div class="repository-list-container">
          <div v-for="repository in paginatedRepositories"
          :key="repository.id"
          class="top-repository-list d-flex justify-content-between list-group-item list-group-item-action">
            <span>{{ repository.name }}</span>
            <font-awesome-icon
              class="view-more-icon"
              :icon="['fas','eye']"
              @click="viewDetails(repository.id)"/>
          </div>
        </div>
      </div>
      <div class="navigation-container d-flex align-items-center justify-content-between mt-2">
        <div class="prev-controls">
          <button @click="previousPage" :disabled="currentPage === 1">Previous</button>
        </div>
        <div class="page-count mx-2">Page: {{ currentPage }}</div>
        <div class="prev-controls">
          <button @click="nextPage" :disabled="currentPage >= maxPage">Next</button>
        </div>
      </div>
    </div>
    <div v-else>
      <repository-details
        v-if="!loading"
        :selected="selectedRepository"
        @update-selected="selectedRepository=$event"
        :view-details-open="viewDetailsOpen"
        @update-view-details-open="viewDetailsOpen=$event" />
    </div>
  </div>
</template>
<script lang="js">
  import { defineComponent } from 'vue';
  import { library } from '@fortawesome/fontawesome-svg-core';
  import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome';
  import { faEye } from '@fortawesome/free-solid-svg-icons';
  import camelcaseKeys from 'camelcase-keys';
  import RepositoryDetails from './RepositoryDetails.vue';

  library.add(faEye);
  export default defineComponent({
    components: {
      FontAwesomeIcon,
      RepositoryDetails
    },
    props: {
      loading: Boolean,
      repositories: Array
    },
    data() {
      return {
        selectedRepository: null,
        viewDetailsOpen: false,
        currentPage: 1,
        repositoriesPerPage: 10
      }
    },
    computed: {
      //logic to get the max number of pages for pagination
      maxPage() {
        if (this.repositories.length > 1) {
          return Math.ceil(this.repositories.length / this.repositoriesPerPage);
        }
        return 1;
      },
      //component to return ten max repos at a time determined by the current selected page
      paginatedRepositories() {
        const start = (this.currentPage - 1) * this.repositoriesPerPage;
        const end = start + this.repositoriesPerPage;
        return this.repositories ? this.repositories.slice(start, end) : [];
      }
    },
    methods: {
      viewDetails(id) {
        const repo = this.repositories?.find(r => r.id === id);
        if (repo)
        {
          //camelcase props on return and format dates to display details properly
          this.selectedRepository = camelcaseKeys(repo);
          this.selectedRepository.createdDate = this.formatDate(this.selectedRepository.createdAt);
          this.selectedRepository.lastPushDate = this.formatDate(this.selectedRepository.createdAt);
          this.viewDetailsOpen = true;
        }
      },
      //format date values in returned repo list for details display
      formatDate(date) {
        return new Date(date).toISOString().split('T')[0];
      },
      //determine the next page based off the current page and max pages
      nextPage () {
        if (this.currentPage < this.maxPage) {
          this.currentPage++;
        }
      },
      //determine the previous page based off the current page and minimum number of pages
      previousPage () {
        if (this.currentPage > 1) {
          this.currentPage--;
        }
      }
    }
  });
</script>
<style lang="scss" scoped>
.header {
  display: flex;
  flex-direction: column;
  align-items: center;
}
.logo {
  height: 40px;
  width: auto;
}
.view-more-icon {
  cursor: pointer;
  color: gray;
}
</style>
